using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Deliveries;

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
    string Currency)
{
    public static DeliveryResponse From(DeliveryRecord delivery)
    {
        return new DeliveryResponse(
            delivery.Id,
            delivery.Date,
            delivery.BrandId,
            delivery.CampaignId,
            delivery.SupplierId,
            delivery.PlacementId,
            delivery.Impressions,
            delivery.Clicks,
            delivery.Cost,
            delivery.Currency);
    }
}
