using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Models.Proposals;

public record ProposalView(
    string Id,
    ActionType Type,
    int BrandId,
    int PoId,
    decimal Amount,
    string Currency,
    ProposalStatus Status,
    PolicyDecision Decision,
    int PolicyRule,
    string PolicyReason,
    double Confidence,
    string Rationale,
    DateTimeOffset ExpiresAt,
    int? ExecutionOrderId,
    string? FailureReason)
{
    public static ProposalView From(Proposal proposal)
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
}
