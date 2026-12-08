using BudgetAgent.McpServer.Metrics.Models;

namespace BudgetAgent.McpServer.Models;

public record PlacementPerformanceItem(int PlacementId, decimal ListCpm, EffectivenessMetrics Metrics);
