using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Models.Proposals;

public record ProposalDetailsResponse(
    string Id,
    ProposedAction Action,
    string RunId,
    string RequestedBy,
    RunTrigger Trigger,
    DateTimeOffset CreatedAt,
    BudgetSnapshot SnapshotAtDecision,
    ActionType BaselineType,
    ConfidenceResult Confidence,
    PolicyEvaluation Evaluation,
    ProposalStatus Status,
    IReadOnlyList<ProposalTransition> History,
    int? ExecutionOrderId,
    string? FailureReason,
    string? ReviewerReason)
{
    public static ProposalDetailsResponse From(Proposal proposal)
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
