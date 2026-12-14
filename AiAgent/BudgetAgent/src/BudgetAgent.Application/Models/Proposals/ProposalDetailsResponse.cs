using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;

namespace BudgetAgent.Application.Models.Proposals;

public record ProposalDetailsResponse(
    int Id,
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
    IReadOnlyList<ProposalTransitionResponse> History,
    int? ExecutionOrderId,
    string? FailureReason,
    string? ReviewerReason);
