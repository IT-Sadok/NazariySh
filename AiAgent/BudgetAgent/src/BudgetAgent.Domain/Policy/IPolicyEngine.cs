using BudgetAgent.Domain.Options;

namespace BudgetAgent.Domain.Policy;

public interface IPolicyEngine
{
    PolicyEvaluation Evaluate(PolicyInput input, PolicyOptions options, DateTimeOffset now);
}
