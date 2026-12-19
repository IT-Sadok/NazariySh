using BudgetAgent.McpServer.Metrics.Models;

namespace BudgetAgent.McpServer.Metrics;

public interface IEffectivenessCalculator
{
    EffectivenessMetrics Calculate(
        int id,
        string name,
        IReadOnlyCollection<DeliveryFact> deliveries,
        long? plannedImpressionsToDate = null);
}
