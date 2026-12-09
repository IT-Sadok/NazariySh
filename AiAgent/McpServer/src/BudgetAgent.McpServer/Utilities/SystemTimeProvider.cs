using BudgetAgent.McpServer.Interfaces;

namespace BudgetAgent.McpServer.Utilities;

public class SystemTimeProvider : ITimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
}
