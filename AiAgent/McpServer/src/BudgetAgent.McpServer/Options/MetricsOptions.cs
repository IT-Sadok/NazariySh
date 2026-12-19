namespace BudgetAgent.McpServer.Options;

public class MetricsOptions
{
    public const string SectionName = "Metrics";

    public int BurnWindowDays { get; set; } = 14;

    public int MaxDataAgeInMinutes { get; set; } = 1440;

    public decimal InvoiceTolerance { get; set; } = 0.01m;
}
