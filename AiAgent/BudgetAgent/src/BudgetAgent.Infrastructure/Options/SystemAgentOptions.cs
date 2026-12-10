namespace BudgetAgent.Infrastructure.Options;

public class SystemAgentOptions
{
    public const string SectionName = "SystemAgent";

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
