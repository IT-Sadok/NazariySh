using BudgetAgent.McpServer.Metrics.Models;

namespace BudgetAgent.McpServer.Models;

public record SupplierPerformanceResult(
    int BrandId,
    string Currency,
    DateOnly From,
    DateOnly To,
    EffectivenessMetrics Metrics,
    string Notes,
    DateTimeOffset AsOf);
