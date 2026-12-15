using BudgetAgent.McpServer.Metrics.Models;

namespace BudgetAgent.McpServer.Metrics;

public class EffectivenessCalculator : IEffectivenessCalculator
{
    public EffectivenessMetrics Calculate(
        int id,
        string name,
        IReadOnlyCollection<DeliveryFact> deliveries,
        long? plannedImpressionsToDate = null)
    {
        var impressions = deliveries.Sum(d => d.Impressions);
        var clicks = deliveries.Sum(d => d.Clicks);
        var cost = deliveries.Sum(d => d.Cost);

        var ctr = impressions > 0 ? (decimal)clicks / impressions * 100 : 0m;
        var ecpm = impressions > 0 ? cost / impressions * 1000 : 0m;
        decimal? cpc = clicks > 0 ? Math.Round(cost / clicks, 2) : null;
        decimal? deliveryRate = plannedImpressionsToDate is > 0
            ? Math.Round((decimal)impressions / plannedImpressionsToDate.Value * 100, 1)
            : null;

        return new EffectivenessMetrics(
            id,
            name,
            impressions,
            clicks,
            MetricsCalculator.Money(cost),
            Math.Round(ctr, 3),
            Math.Round(ecpm, 2),
            cpc,
            deliveryRate);
    }
}
