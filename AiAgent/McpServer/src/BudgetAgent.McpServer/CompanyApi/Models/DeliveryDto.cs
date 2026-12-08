namespace BudgetAgent.McpServer.CompanyApi.Models;

public record DeliveryDto(
    DateOnly Date,
    int BrandId,
    int CampaignId,
    int SupplierId,
    int PlacementId,
    long Impressions,
    long Clicks,
    decimal Cost,
    string Currency);
