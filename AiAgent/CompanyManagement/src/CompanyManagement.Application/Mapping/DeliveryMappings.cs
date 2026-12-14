using CompanyManagement.Application.Models.Deliveries;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class DeliveryMappings
{
    public static DeliveryResponse ToResponse(this DeliveryRecord delivery)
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
