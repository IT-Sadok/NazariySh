namespace BudgetAgent.Infrastructure.Options;

public class AnthropicOptions
{
    public const string SectionName = "Anthropic";

    public string? ApiKey { get; set; }

    public string Model { get; set; } = "claude-sonnet-5-5";

    public int MaxOutputTokens { get; set; } = 16_000;
}
