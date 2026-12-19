using BudgetAgent.Domain.Options;

namespace BudgetAgent.Domain.Policy;

public interface IConfidenceCalculator
{
    ConfidenceResult Compute(ConfidenceInput input, PolicyOptions options, DateTimeOffset now);
}
