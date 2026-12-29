using System.ComponentModel.DataAnnotations;

namespace BudgetAgent.Domain.Options;

public class ServicesOptions
{
    public const string SectionName = "Services";

    [Required]
    [Url]
    public string McpServer { get; set; } = string.Empty;
}
