namespace BudgetAgent.McpServer.Interfaces;

public interface ITimeProvider
{
    DateTimeOffset UtcNow { get; }

    DateOnly Today { get; }
}
