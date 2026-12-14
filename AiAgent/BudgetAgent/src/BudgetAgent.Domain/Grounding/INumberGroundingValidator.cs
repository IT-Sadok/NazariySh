namespace BudgetAgent.Domain.Grounding;

public interface INumberGroundingValidator
{
    GroundingResult Validate(string answer, IEnumerable<string> sources);
}
