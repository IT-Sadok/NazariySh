namespace BudgetAgent.Application.Options;

public class AgentOptions
{
    public const string SectionName = "Agent";

    public int MaxIterations { get; set; } = 8;

    public int TimeoutInMinutes { get; set; } = 2;

    public long MaxTokensPerRun { get; set; } = 300_000;
}
