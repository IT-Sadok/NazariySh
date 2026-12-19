using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Models.Proposals;

public record ProposalResponse(
    int Id,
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
    string? FailureReason);
