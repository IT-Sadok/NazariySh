using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Policy;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Domain.Entities;

public class Proposal : BaseEntity
{
    public string IdempotencyKey { get; set; } = null!;

    public string DraftId { get; set; } = null!;

    public ActionType ActionType { get; set; }

    public int BrandId { get; set; }

    public int PoId { get; set; }

    public int? CampaignId { get; set; }

    public int? PlacementId { get; set; }

    public int? FromSupplierId { get; set; }

    public int? ToSupplierId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string Rationale { get; set; } = null!;

    public List<string> EvidenceRefs { get; set; } = [];

    public bool Reversible { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public string RunId { get; set; } = null!;

    public string RequestedBy { get; set; } = null!;

    public RunTrigger Trigger { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public PolicyDecision PolicyDecision { get; set; }

    public int PolicyRule { get; set; }

    public string PolicyReason { get; set; } = null!;

    public string PolicyVersion { get; set; } = null!;

    public double ConfidenceScore { get; set; }

    public ProposalStatus Status { get; set; } = ProposalStatus.Proposed;

    public int? ExecutionOrderId { get; set; }

    public string? FailureReason { get; set; }

    public ProposalEvaluation Evaluation { get; set; } = null!;

    public ProposalConfidence Confidence { get; set; } = null!;

    public ProposalSnapshot Snapshot { get; set; } = null!;

    public ICollection<ProposalTransitionHistory> History { get; set; } = [];

    public void TransitionTo(ProposalTransitionRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (!ProposalLifecycle.CanTransition(Status, request.To))
        {
            throw new ConflictException($"Proposal '{Id}' cannot move from {Status} to {request.To}.");
        }

        History.Add(new ProposalTransitionHistory
        {
            From = Status,
            To = request.To,
            At = request.At,
            Actor = request.Actor,
            Reason = request.Reason,
            PolicyVersion = PolicyVersion
        });

        Status = request.To;
    }
}
