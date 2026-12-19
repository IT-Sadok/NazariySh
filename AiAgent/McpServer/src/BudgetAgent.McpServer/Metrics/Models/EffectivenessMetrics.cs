namespace BudgetAgent.McpServer.Metrics.Models;

public record EffectivenessMetrics(
    int Id,
    string Name,
    long Impressions,
    long Clicks,
    decimal Cost,
    decimal CtrPercent,
    decimal Ecpm,
    decimal? Cpc,
    decimal? DeliveryRatePercent);
