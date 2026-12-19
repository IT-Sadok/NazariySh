namespace BudgetAgent.Application.Options;

public class PromptOptions
{
    public const string SectionName = "Prompts";

    public string Version { get; set; } = string.Empty;

    public string[] System { get; set; } = [];

    public string[] GroundingCorrection { get; set; } = [];
}
