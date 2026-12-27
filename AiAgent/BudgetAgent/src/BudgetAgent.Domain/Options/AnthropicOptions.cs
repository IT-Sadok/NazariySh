using System.ComponentModel.DataAnnotations;

namespace BudgetAgent.Domain.Options;

public class AnthropicOptions
{
    public const string SectionName = "Anthropic";

    public string? ApiKey { get; set; }

    [Required]
    public string Model { get; set; } = string.Empty;

    [Range(1, 128_000)]
    public int MaxOutputTokens { get; set; } = 16_000;
}
