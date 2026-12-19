namespace CompanyManagement.Application.Models.Deliveries;

public record DeliveryResponse(
    int Id,
    DateOnly Date,
    int BrandId,
    int CampaignId,
    int SupplierId,
    int PlacementId,
    long Impressions,
    long Clicks,
    decimal Cost,
    string Currency);
