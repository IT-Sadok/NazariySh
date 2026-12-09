using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Domain.Proposals;

public class Proposal(
    string id,
    ProposedAction action,
    string runId,
    string requestedBy,
    RunTrigger trigger,
    DateTimeOffset createdAt,
    BudgetSnapshot snapshotAtDecision,
    ActionType baselineType,
    ConfidenceResult confidence,
    PolicyEvaluation evaluation)
{
    public string Id { get; } = id;
    public ProposedAction Action { get; } = action;
    public string RunId { get; } = runId;
    public string RequestedBy { get; } = requestedBy;
    public RunTrigger Trigger { get; } = trigger;
    public DateTimeOffset CreatedAt { get; } = createdAt;
    public BudgetSnapshot SnapshotAtDecision { get; } = snapshotAtDecision;
    public ActionType BaselineType { get; } = baselineType;
    public ConfidenceResult Confidence { get; } = confidence;
    public PolicyEvaluation Evaluation { get; } = evaluation;

    public ProposalStatus Status { get; private set; } = ProposalStatus.Proposed;
    public List<ProposalTransition> History { get; } = [];
    public int? ExecutionOrderId { get; set; }
    public string? FailureReason { get; set; }
    public string? ReviewerReason { get; set; }

    public void TransitionTo(ProposalTransitionRequest request)
    {
        if (!ProposalLifecycle.CanTransition(Status, request.To))
        {
            throw new ConflictException($"Proposal '{Id}' cannot move from {Status} to {request.To}.");
        }

        History.Add(new ProposalTransition(Status, request.To, request.At, request.Actor, request.Reason, Evaluation.PolicyVersion));
        Status = request.To;
    }
}
