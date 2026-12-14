namespace BudgetAgent.Application.Agent;

public interface IPromptProvider
{
    string Version { get; }

    string System(DateTimeOffset now);

    string GroundingCorrection(IEnumerable<string> figures);
}
