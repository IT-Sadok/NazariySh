using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Policy;

public record PolicyEvaluation(
    PolicyDecision Decision,
    int Rule,
    string Reason,
    string PolicyVersion,
    double Confidence,
    double AutoThreshold,
    double ApprovalThreshold,
    decimal SpendLimit,
    bool ShadowDowngraded);
