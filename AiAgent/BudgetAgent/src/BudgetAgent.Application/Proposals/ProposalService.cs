using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.DTOs.Proposals;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Execution;
using BudgetAgent.Application.Notifications;
using BudgetAgent.Application.Policy;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Proposals;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;

namespace BudgetAgent.Application.Proposals;

public class ProposalService(
    IProposalStore store,
    IBudgetDataReader dataReader,
    IPolicyState policyState,
    IProposalExecutor executor,
    INotificationStore notifications,
    IAuditLog audit,
    ITimeProvider clock) : IProposalService
{
    public async Task<ProposalView> SubmitAsync(
        ActionDraft draft,
        IReadOnlyList<string> evidenceRefs,
        RunContext context,
        string? forceNotifyReason,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);

        // Expired approvals are otherwise still active and would absorb the new proposal as a duplicate.
        ExpireDue();

        var now = clock.UtcNow;
        var action = ActionCatalog.ToProposedAction(draft, evidenceRefs, now);
        var policy = policyState.Current;
        var snapshot = await dataReader.GetSnapshotAsync(action.BrandId, SystemUser.Id, cancellationToken);
        var baseline = BaselineRecommender.Recommend(snapshot);
        var confidence = ConfidenceCalculator.Compute(
            action,
            snapshot,
            baseline.Type,
            store.GetHistory(action.BrandId, action.Type),
            TimeSpan.FromMinutes(policy.MaxDataAgeInMinutes),
            policy.ConfidenceWeights,
            now);

        var evaluation = PolicyEngine.Evaluate(action, snapshot, confidence.Score, policy, now);
        if (forceNotifyReason is not null)
        {
            evaluation = evaluation with { Decision = PolicyDecision.NotifyOnly, Rule = 0, Reason = forceNotifyReason };
        }

        var proposal = store.AddOrGetActive(
            new Proposal(
                $"prp-{Guid.NewGuid():N}"[..16],
                action,
                context.RunId,
                context.UserId,
                context.Trigger,
                now,
                snapshot,
                baseline.Type,
                confidence,
                evaluation),
            out var created);

        if (!created)
        {
            audit.Write(context.RunId, "ProposalDeduplicated", new { existingProposalId = proposal.Id, action.IdempotencyKey });
            return ProposalView.From(proposal);
        }

        audit.Write(context.RunId, "PolicyDecision", new
        {
            proposalId = proposal.Id,
            action,
            baseline,
            confidence,
            evaluation,
            snapshotAsOf = snapshot.AsOf
        });

        var status = ProposalLifecycle.StatusFor(evaluation.Decision);
        store.Transition(proposal, status, "policy-engine", evaluation.Reason, now);

        await DispatchAsync(proposal, context);
        return ProposalView.From(proposal);
    }

    public async Task<ProposalView> AcceptAsync(string proposalId, string userId, CancellationToken cancellationToken)
    {
        var proposal = store.Get(proposalId);
        await EnsureAccessAsync(proposal, userId, cancellationToken);
        ExpireIfDue(proposal);

        store.Transition(proposal, ProposalStatus.Accepted, userId, "Accepted by reviewer.", clock.UtcNow);
        audit.Write(proposal.RunId, "ProposalAccepted", new { proposalId, userId });

        await executor.ExecuteAsync(proposal, userId);
        return ProposalView.From(proposal);
    }

    public async Task<ProposalView> RejectAsync(string proposalId, string userId, string? reason, CancellationToken cancellationToken)
    {
        var proposal = store.Get(proposalId);
        await EnsureAccessAsync(proposal, userId, cancellationToken);
        ExpireIfDue(proposal);

        proposal.ReviewerReason = reason;
        store.Transition(proposal, ProposalStatus.Rejected, userId, string.IsNullOrWhiteSpace(reason) ? "Rejected by reviewer." : reason, clock.UtcNow);
        audit.Write(proposal.RunId, "ProposalRejected", new { proposalId, userId, reason });
        return ProposalView.From(proposal);
    }

    public async Task<IReadOnlyList<ProposalView>> ListAsync(string userId, ProposalStatus? status, int? brandId, CancellationToken cancellationToken)
    {
        ExpireDue();

        var brands = await dataReader.ListActiveBrandIdsAsync(userId, cancellationToken);
        return store.List(status, brandId)
            .Where(p => brands.Contains(p.Action.BrandId))
            .Select(ProposalView.From)
            .ToList();
    }

    public async Task<ProposalDetailsResponse> GetAsync(string id, string userId, CancellationToken cancellationToken)
    {
        var proposal = store.Get(id);
        await EnsureAccessAsync(proposal, userId, cancellationToken);
        return ProposalDetailsResponse.From(proposal);
    }

    public int ExpireDue()
    {
        var count = 0;
        foreach (var proposal in store.List(ProposalStatus.PendingApproval))
        {
            if (ExpireIfDue(proposal, throwIfExpired: false))
            {
                count++;
            }
        }

        return count;
    }

    private bool ExpireIfDue(Proposal proposal, bool throwIfExpired = true)
    {
        var now = clock.UtcNow;
        if (proposal.Status != ProposalStatus.PendingApproval || proposal.Action.ExpiresAt > now)
        {
            return false;
        }

        store.Transition(proposal, ProposalStatus.Expired, "system", "Not reviewed before it expired.", now);
        audit.Write(proposal.RunId, "ProposalExpired", new { proposalId = proposal.Id });

        return throwIfExpired
            ? throw new ConflictException($"Proposal '{proposal.Id}' expired at {proposal.Action.ExpiresAt:u}.")
            : true;
    }

    private async Task EnsureAccessAsync(Proposal proposal, string userId, CancellationToken cancellationToken)
    {
        var brands = await dataReader.ListActiveBrandIdsAsync(userId, cancellationToken);
        if (!brands.Contains(proposal.Action.BrandId))
        {
            throw new ForbiddenException($"User '{userId}' has no access to brand '{proposal.Action.BrandId}'.");
        }
    }

    private async Task DispatchAsync(Proposal proposal, RunContext context)
    {
        var action = proposal.Action;
        var summary = $"{action.Type} {action.Amount:N2} {action.Currency} for {action.BrandId}";

        switch (proposal.Status)
        {
            case ProposalStatus.AutoApproved:
                await executor.ExecuteAsync(proposal, "policy-engine");
                break;
            case ProposalStatus.PendingApproval:
                notifications.Add("Action", action.BrandId, "Approval needed", $"{summary}. {proposal.Evaluation.Reason}", proposal.Id, context.RunId);
                break;
            case ProposalStatus.Notified:
                notifications.Add("Info", action.BrandId, "Budget situation needs attention", $"Suggested: {summary}. Not sent for approval: {proposal.Evaluation.Reason}", proposal.Id, context.RunId);
                break;
            case ProposalStatus.RejectedByPolicy:
                notifications.Add("Warning", action.BrandId, "Recommendation rejected by policy", $"{summary}. {proposal.Evaluation.Reason}", proposal.Id, context.RunId);
                break;
        }
    }
}
