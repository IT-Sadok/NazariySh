using BudgetAgent.McpServer.Metrics.Models;

namespace BudgetAgent.McpServer.Models;

public record CampaignEffectivenessResult(
    int CampaignId,
    int BrandId,
    string Currency,
    decimal Budget,
    long TargetImpressions,
    long PlannedImpressionsToDate,
    EffectivenessMetrics Metrics,
    DateTimeOffset AsOf);
