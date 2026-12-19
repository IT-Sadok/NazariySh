namespace BudgetAgent.McpServer.Models;

public record PlacementPerformanceResult(
    int BrandId,
    int SupplierId,
    string Currency,
    DateOnly From,
    DateOnly To,
    IReadOnlyList<PlacementPerformanceItem> Placements,
    DateTimeOffset AsOf);
