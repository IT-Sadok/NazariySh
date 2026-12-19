namespace BudgetAgent.Infrastructure.Options;

public class ServicesOptions
{
    public const string SectionName = "Services";

    public string CompanyApi { get; set; } = "https://localhost:7100";

    public string McpServer { get; set; } = "https://localhost:7200/mcp";
}
