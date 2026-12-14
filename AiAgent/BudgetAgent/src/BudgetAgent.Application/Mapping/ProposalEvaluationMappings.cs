using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Policy;

namespace BudgetAgent.Application.Mapping;

public static class ProposalEvaluationMappings
{
    public static ProposalEvaluation ToEntity(this PolicyEvaluation evaluation)
    {
        return new ProposalEvaluation
        {
            AutoThreshold = evaluation.AutoThreshold,
            ApprovalThreshold = evaluation.ApprovalThreshold,
            SpendLimit = evaluation.SpendLimit,
            ShadowDowngraded = evaluation.ShadowDowngraded
        };
    }
}
