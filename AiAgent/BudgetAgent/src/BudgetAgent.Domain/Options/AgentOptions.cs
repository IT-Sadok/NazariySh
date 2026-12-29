using System.ComponentModel.DataAnnotations;

namespace BudgetAgent.Domain.Options;

public class AgentOptions
{
    public const string SectionName = "Agent";

    public int MaxIterations { get; set; } = 8;

    public int TimeoutInSeconds { get; set; } = 120;

    [Range(1_000, 10_000_000)]
    public long MaxTokensPerRun { get; set; } = 300_000;

    public TimeSpan Timeout => TimeSpan.FromSeconds(TimeoutInSeconds);
}
