using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Mapping;

public static class ProposalMappings
{
    public static ProposalView ToView(this Proposal proposal)
    {
        return new ProposalView(
            proposal.Id,
            proposal.Action.Type,
            proposal.Action.BrandId,
            proposal.Action.PoId,
            proposal.Action.Amount,
            proposal.Action.Currency,
            proposal.Status,
            proposal.Evaluation.Decision,
            proposal.Evaluation.Rule,
            proposal.Evaluation.Reason,
            proposal.Confidence.Score,
            proposal.Action.Rationale,
            proposal.Action.ExpiresAt,
            proposal.ExecutionOrderId,
            proposal.FailureReason);
    }

    public static ProposalDetailsResponse ToDetailsResponse(this Proposal proposal)
    {
        return new ProposalDetailsResponse(
            proposal.Id,
            proposal.Action,
            proposal.RunId,
            proposal.RequestedBy,
            proposal.Trigger,
            proposal.CreatedAt,
            proposal.SnapshotAtDecision,
            proposal.BaselineType,
            proposal.Confidence,
            proposal.Evaluation,
            proposal.Status,
            proposal.History.ToList(),
            proposal.ExecutionOrderId,
            proposal.FailureReason,
            proposal.ReviewerReason);
    }
}
