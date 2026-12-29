using System.ComponentModel.DataAnnotations;

namespace BudgetAgent.Domain.Options;

public class PromptOptions
{
    public const string SectionName = "Prompts";

    [Required]
    [MinLength(1)]
    public string[] System { get; set; } = [];
}
