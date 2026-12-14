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
    string? ReviewerReason);
