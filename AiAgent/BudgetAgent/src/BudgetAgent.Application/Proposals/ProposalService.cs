using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Mapping;
using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Application.Models.Proposals;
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
    IBaselineRecommender baselineRecommender,
    IConfidenceCalculator confidenceCalculator,
    IPolicyEngine policyEngine,
    INotificationStore notifications,
    IAuditLog audit,
    ITimeProvider clock,
    IUserContext userContext) : IProposalService
{
    public async Task<ProposalView> SubmitAsync(SubmitProposalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var (draft, evidenceRefs, context, forceNotifyReason) = request;
        ArgumentNullException.ThrowIfNull(draft);

        // Expired approvals are otherwise still active and would absorb the new proposal as a duplicate.
        ExpireDue();

        var now = clock.UtcNow;
        var action = ActionCatalog.ToProposedAction(draft, evidenceRefs, now);
        var policy = policyState.Current;
        var snapshot = await dataReader.GetSnapshotAsync(action.BrandId, SystemUser.Id, cancellationToken);
        var baseline = baselineRecommender.Recommend(snapshot);
        var confidence = confidenceCalculator.Compute(
            new ConfidenceInput(action, snapshot, baseline.Type, store.GetHistory(action.BrandId, action.Type)),
            policy,
            now);

        var evaluation = policyEngine.Evaluate(new PolicyInput(action, snapshot, confidence.Score), policy, now);
        if (forceNotifyReason is not null)
        {
            evaluation = evaluation with { Decision = PolicyDecision.NotifyOnly, Rule = 0, Reason = forceNotifyReason };
        }

        var proposal = new Proposal(
            $"prp-{Guid.NewGuid():N}"[..16],
            action,
            context.RunId,
            context.UserId,
            context.Trigger,
            now,
            snapshot,
            baseline.Type,
            confidence,
            evaluation);

        if (!store.TryAdd(proposal))
        {
            var duplicate = store.FindActive(action.IdempotencyKey)
                ?? throw new ConflictException($"The proposal already open for '{action.IdempotencyKey}' was resolved a moment ago; submit the action again.");

            audit.Write(context.RunId, AuditEventType.ProposalDeduplicated, new { existingProposalId = duplicate.Id, action.IdempotencyKey });
            return duplicate.ToView();
        }

        audit.Write(context.RunId, AuditEventType.PolicyDecision, new
        {
            proposalId = proposal.Id,
            action,
            baseline,
            confidence,
            evaluation,
            snapshotAsOf = snapshot.AsOf
        });

        var status = ProposalLifecycle.StatusFor(evaluation.Decision);
        store.Transition(proposal, new ProposalTransitionRequest(status, ProposalActors.PolicyEngine, evaluation.Reason, now));

        await DispatchAsync(proposal, context);
        return proposal.ToView();
    }

    public async Task<ProposalView> AcceptAsync(string proposalId, CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;
        var proposal = store.Get(proposalId);
        await EnsureAccessAsync(proposal, userId, cancellationToken);
        ExpireIfDue(proposal);

        store.Transition(proposal, new ProposalTransitionRequest(ProposalStatus.Accepted, userId, "Accepted by reviewer.", clock.UtcNow));
        audit.Write(proposal.RunId, AuditEventType.ProposalAccepted, new { proposalId, userId });

        await executor.ExecuteAsync(proposal, userId);
        return proposal.ToView();
    }

    public async Task<ProposalView> RejectAsync(string proposalId, string? reason, CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;
        var proposal = store.Get(proposalId);
        await EnsureAccessAsync(proposal, userId, cancellationToken);
        ExpireIfDue(proposal);

        proposal.ReviewerReason = reason;
        store.Transition(proposal, new ProposalTransitionRequest(
            ProposalStatus.Rejected,
            userId,
            string.IsNullOrWhiteSpace(reason) ? "Rejected by reviewer." : reason,
            clock.UtcNow));
        audit.Write(proposal.RunId, AuditEventType.ProposalRejected, new { proposalId, userId, reason });
        return proposal.ToView();
    }

    public async Task<IReadOnlyList<ProposalView>> GetAllAsync(ProposalsQueryRequest request, CancellationToken cancellationToken)
    {
        ExpireDue();

        var brands = await dataReader.ListActiveBrandIdsAsync(userContext.UserId, cancellationToken);
        return store.List(request.Status, request.BrandId)
            .Where(p => brands.Contains(p.Action.BrandId))
            .Select(p => p.ToView())
            .ToList();
    }

    public async Task<ProposalDetailsResponse> GetAsync(string id, CancellationToken cancellationToken)
    {
        var proposal = store.Get(id);
        await EnsureAccessAsync(proposal, userContext.UserId, cancellationToken);
        return proposal.ToDetailsResponse();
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

        store.Transition(proposal, new ProposalTransitionRequest(ProposalStatus.Expired, ProposalActors.System, "Not reviewed before it expired.", now));
        audit.Write(proposal.RunId, AuditEventType.ProposalExpired, new { proposalId = proposal.Id });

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
                await executor.ExecuteAsync(proposal, ProposalActors.PolicyEngine);
                break;
            case ProposalStatus.PendingApproval:
                notifications.Add(new NewNotification(
                    Severity: "Action",
                    BrandId: action.BrandId,
                    Title: "Approval needed",
                    Message: $"{summary}. {proposal.Evaluation.Reason}",
                    ProposalId: proposal.Id,
                    RunId: context.RunId));
                break;
            case ProposalStatus.Notified:
                notifications.Add(new NewNotification(
                    Severity: "Info",
                    BrandId: action.BrandId,
                    Title: "Budget situation needs attention",
                    Message: $"Suggested: {summary}. Not sent for approval: {proposal.Evaluation.Reason}",
                    ProposalId: proposal.Id,
                    RunId: context.RunId));
                break;
            case ProposalStatus.RejectedByPolicy:
                notifications.Add(new NewNotification(
                    Severity: "Warning",
                    BrandId: action.BrandId,
                    Title: "Recommendation rejected by policy",
                    Message: $"{summary}. {proposal.Evaluation.Reason}",
                    ProposalId: proposal.Id,
                    RunId: context.RunId));
                break;
        }
    }
}
