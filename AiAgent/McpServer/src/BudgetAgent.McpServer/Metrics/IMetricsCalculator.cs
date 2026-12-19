using BudgetAgent.McpServer.Metrics.Models;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Metrics;

public interface IMetricsCalculator
{
    BudgetSnapshot Calculate(SnapshotInput input, DateTimeOffset now);
}
