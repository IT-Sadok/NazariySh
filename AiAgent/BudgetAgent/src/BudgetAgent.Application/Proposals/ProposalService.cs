using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Execution;
using BudgetAgent.Application.Mapping;
using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Application.Policy;
using BudgetAgent.Application.Repositories;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Entities;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using Microsoft.EntityFrameworkCore;

namespace BudgetAgent.Application.Proposals;

public class ProposalService(
    IProposalRepository proposals,
    IUnitOfWork unitOfWork,
    IBudgetDataReader dataReader,
    IPolicyState policyState,
    IProposalExecutor executor,
    IBaselineRecommender baselineRecommender,
    IConfidenceCalculator confidenceCalculator,
    IPolicyEngine policyEngine,
    INotificationRepository notifications,
    IAuditLog audit,
    ITimeProvider clock,
    IUserContext userContext) : IProposalService
{
    public async Task<ProposalResponse> SubmitAsync(SubmitProposalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var (draft, evidenceRefs, context, forceNotifyReason) = request;
        ArgumentNullException.ThrowIfNull(draft);

        // Expired approvals are otherwise still active and would absorb the new proposal as a duplicate.
        await ExpireDueAsync(cancellationToken);

        var now = clock.UtcNow;
        var action = ActionCatalog.ToProposedAction(draft, evidenceRefs, now);
        var policy = policyState.Current;
        var snapshot = await dataReader.GetSnapshotAsync(action.BrandId, SystemUser.Id, cancellationToken);
        var baseline = baselineRecommender.Recommend(snapshot);
        var history = await proposals.GetDecisionHistoryAsync(action.BrandId, action.Type, cancellationToken);
        var confidence = confidenceCalculator.Compute(new ConfidenceInput(action, snapshot, baseline.Type, history), policy, now);

        var evaluation = policyEngine.Evaluate(new PolicyInput(action, snapshot, confidence.Score), policy, now);
        if (forceNotifyReason is not null)
        {
            evaluation = evaluation with { Decision = PolicyDecision.NotifyOnly, Rule = 0, Reason = forceNotifyReason };
        }

        var proposal = new Proposal
        {
            IdempotencyKey = action.IdempotencyKey,
            DraftId = action.DraftId,
            ActionType = action.Type,
            BrandId = action.BrandId,
            PoId = action.PoId,
            CampaignId = action.CampaignId,
            PlacementId = action.PlacementId,
            FromSupplierId = action.FromSupplierId,
            ToSupplierId = action.ToSupplierId,
            Amount = action.Amount,
            Currency = action.Currency,
            Rationale = action.Rationale,
            EvidenceRefs = [.. action.EvidenceRefs],
            Reversible = action.Reversible,
            ExpiresAt = action.ExpiresAt,
            RunId = context.RunId,
            RequestedBy = context.UserId,
            Trigger = context.Trigger,
            CreatedAt = now,
            PolicyDecision = evaluation.Decision,
            PolicyRule = evaluation.Rule,
            PolicyReason = evaluation.Reason,
            PolicyVersion = evaluation.PolicyVersion,
            ConfidenceScore = confidence.Score,
            Evaluation = evaluation.ToEntity(),
            Confidence = confidence.ToEntity(baseline.Type),
            Snapshot = snapshot.ToEntity()
        };

        // Decided before the insert, so a proposal is never stored as Proposed, an active status nothing would ever move it out of.
        var status = ProposalLifecycle.StatusFor(evaluation.Decision);
        proposal.TransitionTo(new ProposalTransitionRequest(status, ProposalActors.PolicyEngine, evaluation.Reason, now));

        // Checked first because notify-only and policy-rejected proposals are inserted with a status the unique index ignores.
        var open = await proposals.FindActiveAsync(action.IdempotencyKey, cancellationToken);
        if (open is not null || !await proposals.TryAddAsync(proposal, cancellationToken))
        {
            var duplicate = open
                ?? await proposals.FindActiveAsync(action.IdempotencyKey, cancellationToken)
                ?? throw new ConflictException($"The proposal already open for '{action.IdempotencyKey}' was resolved a moment ago; submit the action again.");

            audit.Write(context.RunId, AuditEventType.ProposalDeduplicated, new { existingProposalId = duplicate.Id, action.IdempotencyKey });
            return duplicate.ToResponse();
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

        if (proposal.Status == ProposalStatus.AutoApproved)
        {
            var executed = await executor.ExecuteAsync(proposal, ProposalActors.PolicyEngine);
            return executed.ToResponse();
        }

        await NotifyAsync(proposal);
        return proposal.ToResponse();
    }

    public async Task<ProposalResponse> AcceptAsync(int proposalId, CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;
        var proposal = await GetAccessibleAsync(proposalId, userId, cancellationToken);
        await EnsureNotExpiredAsync(proposal, cancellationToken);

        proposal.TransitionTo(new ProposalTransitionRequest(ProposalStatus.Accepted, userId, "Accepted by reviewer.", clock.UtcNow));
        await SaveProposalAsync(proposal, cancellationToken);
        audit.Write(proposal.RunId, AuditEventType.ProposalAccepted, new { proposalId, userId });

        var executed = await executor.ExecuteAsync(proposal, userId);
        return executed.ToResponse();
    }

    public async Task<ProposalResponse> RejectAsync(int proposalId, string? reason, CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;
        var proposal = await GetAccessibleAsync(proposalId, userId, cancellationToken);
        await EnsureNotExpiredAsync(proposal, cancellationToken);

        proposal.TransitionTo(new ProposalTransitionRequest(
            ProposalStatus.Rejected,
            userId,
            string.IsNullOrWhiteSpace(reason) ? "Rejected by reviewer." : reason,
            clock.UtcNow));
        await SaveProposalAsync(proposal, cancellationToken);
        audit.Write(proposal.RunId, AuditEventType.ProposalRejected, new { proposalId, userId, reason });

        return proposal.ToResponse();
    }

    public async Task<IReadOnlyList<ProposalResponse>> GetAllAsync(ProposalsQueryRequest request, CancellationToken cancellationToken)
    {
        await ExpireDueAsync(cancellationToken);

        var brandIds = await dataReader.ListActiveBrandIdsAsync(userContext.UserId, cancellationToken);
        var found = await proposals.GetAllAsync(request, brandIds, cancellationToken);
        return found.Select(p => p.ToResponse()).ToList();
    }

    public async Task<ProposalDetailsResponse> GetAsync(int id, CancellationToken cancellationToken)
    {
        var found = await proposals.GetDetailsAsync(id, cancellationToken);
        var proposal = await EnsureAccessibleAsync(found, id, userContext.UserId, cancellationToken);
        return proposal.ToDetailsResponse();
    }

    public async Task<int> ExpireDueAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var expired = await proposals.GetExpiredPendingAsync(now, cancellationToken);
        if (expired.Count == 0)
        {
            return 0;
        }

        foreach (var proposal in expired)
        {
            Expire(proposal, now);
        }

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request expired or decided these proposals first; drop ours so later saves in this request do not retry it.
            unitOfWork.DiscardChanges();
            return 0;
        }

        return expired.Count;
    }

    private async Task<Proposal> GetAccessibleAsync(int proposalId, string userId, CancellationToken cancellationToken)
    {
        var proposal = await proposals.GetByIdAsync(proposalId, cancellationToken);
        return await EnsureAccessibleAsync(proposal, proposalId, userId, cancellationToken);
    }

    private async Task<Proposal> EnsureAccessibleAsync(Proposal? proposal, int proposalId, string userId, CancellationToken cancellationToken)
    {
        if (proposal is null)
        {
            throw new NotFoundException($"Proposal '{proposalId}' was not found.");
        }

        var brandIds = await dataReader.ListActiveBrandIdsAsync(userId, cancellationToken);
        if (!brandIds.Contains(proposal.BrandId))
        {
            throw new ForbiddenException($"User '{userId}' has no access to brand '{proposal.BrandId}'.");
        }

        return proposal;
    }

    private async Task EnsureNotExpiredAsync(Proposal proposal, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        if (proposal.Status != ProposalStatus.PendingApproval || proposal.ExpiresAt > now)
        {
            return;
        }

        Expire(proposal, now);
        await SaveProposalAsync(proposal, cancellationToken);

        throw new ConflictException($"Proposal '{proposal.Id}' expired at {proposal.ExpiresAt:u}.");
    }

    private async Task SaveProposalAsync(Proposal proposal, CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConflictException($"Proposal '{proposal.Id}' was changed by another request; reload it and try again.", ex);
        }
    }

    private void Expire(Proposal proposal, DateTimeOffset now)
    {
        proposal.TransitionTo(new ProposalTransitionRequest(ProposalStatus.Expired, ProposalActors.System, "Not reviewed before it expired.", now));
        audit.Write(proposal.RunId, AuditEventType.ProposalExpired, new { proposalId = proposal.Id });
    }

    private async Task NotifyAsync(Proposal proposal)
    {
        var notification = NotificationFor(proposal, clock.UtcNow);
        if (notification is null)
        {
            return;
        }

        notifications.Add(notification);
        // The proposal is already stored, so its notification is saved even if the caller has gone away.
        await unitOfWork.SaveChangesAsync(CancellationToken.None);
    }

    private static Notification? NotificationFor(Proposal proposal, DateTimeOffset now)
    {
        var summary = $"{proposal.ActionType} {proposal.Amount:N2} {proposal.Currency} for {proposal.BrandId}";

        return proposal.Status switch
        {
            ProposalStatus.PendingApproval => proposal.ToNotification(
                NotificationSeverity.Action,
                "Approval needed",
                $"{summary}. {proposal.PolicyReason}",
                now),
            ProposalStatus.Notified => proposal.ToNotification(
                NotificationSeverity.Info,
                "Budget situation needs attention",
                $"Suggested: {summary}. Not sent for approval: {proposal.PolicyReason}",
                now),
            ProposalStatus.RejectedByPolicy => proposal.ToNotification(
                NotificationSeverity.Warning,
                "Recommendation rejected by policy",
                $"{summary}. {proposal.PolicyReason}",
                now),
            _ => null
        };
    }
}
