using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;

namespace BudgetAgent.Application.Mapping;

public static class ProposalMappings
{
    public static ProposalTransitionResponse ToResponse(this ProposalTransitionHistory history)
    {
        return new ProposalTransitionResponse(history.From, history.To, history.At, history.Actor, history.Reason, history.PolicyVersion);
    }

    public static ProposedAction ToProposedAction(this Proposal proposal)
    {
        return new ProposedAction
        {
            DraftId = proposal.DraftId,
            Type = proposal.ActionType,
            BrandId = proposal.BrandId,
            PoId = proposal.PoId,
            CampaignId = proposal.CampaignId,
            PlacementId = proposal.PlacementId,
            FromSupplierId = proposal.FromSupplierId,
            ToSupplierId = proposal.ToSupplierId,
            Amount = proposal.Amount,
            Currency = proposal.Currency,
            Rationale = proposal.Rationale,
            EvidenceRefs = [.. proposal.EvidenceRefs],
            Reversible = proposal.Reversible,
            ExpiresAt = proposal.ExpiresAt,
            IdempotencyKey = proposal.IdempotencyKey
        };
    }

    public static PolicyEvaluation ToPolicyEvaluation(this Proposal proposal)
    {
        return new PolicyEvaluation(
            proposal.PolicyDecision,
            proposal.PolicyRule,
            proposal.PolicyReason,
            proposal.PolicyVersion,
            proposal.ConfidenceScore,
            proposal.Evaluation.AutoThreshold,
            proposal.Evaluation.ApprovalThreshold,
            proposal.Evaluation.SpendLimit,
            proposal.Evaluation.ShadowDowngraded);
    }

    public static ConfidenceResult ToConfidenceResult(this Proposal proposal)
    {
        return new ConfidenceResult(
            proposal.ConfidenceScore,
            new ConfidenceSignals(
                proposal.Confidence.Freshness,
                proposal.Confidence.ForecastStability,
                proposal.Confidence.HistoricalAcceptRate,
                proposal.Confidence.BaselineAgreement));
    }

    public static ProposalResponse ToResponse(this Proposal proposal)
    {
        return new ProposalResponse(
            proposal.Id,
            proposal.ActionType,
            proposal.BrandId,
            proposal.PoId,
            proposal.Amount,
            proposal.Currency,
            proposal.Status,
            proposal.PolicyDecision,
            proposal.PolicyRule,
            proposal.PolicyReason,
            proposal.ConfidenceScore,
            proposal.Rationale,
            proposal.ExpiresAt,
            proposal.ExecutionOrderId,
            proposal.FailureReason);
    }

    public static ProposalDetailsResponse ToDetailsResponse(this Proposal proposal)
    {
        return new ProposalDetailsResponse(
            proposal.Id,
            proposal.ToProposedAction(),
            proposal.RunId,
            proposal.RequestedBy,
            proposal.Trigger,
            proposal.CreatedAt,
            proposal.Snapshot.ToModel(),
            proposal.Confidence.BaselineType,
            proposal.ToConfidenceResult(),
            proposal.ToPolicyEvaluation(),
            proposal.Status,
            proposal.History.Select(h => h.ToResponse()).ToList(),
            proposal.ExecutionOrderId,
            proposal.FailureReason,
            proposal.History.LastOrDefault(h => h.To == ProposalStatus.Rejected)?.Reason);
    }
}
