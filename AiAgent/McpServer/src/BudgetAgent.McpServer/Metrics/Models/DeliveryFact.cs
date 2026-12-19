namespace BudgetAgent.McpServer.Metrics.Models;

public record DeliveryFact(
    DateOnly Date,
    int CampaignId,
    int SupplierId,
    int PlacementId,
    long Impressions,
    long Clicks,
    decimal Cost);
