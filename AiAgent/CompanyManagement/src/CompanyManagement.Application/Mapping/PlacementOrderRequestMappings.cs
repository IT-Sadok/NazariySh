using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class PlacementOrderRequestMappings
{
    public static OrderFingerprint ToFingerprint(this PlacementOrderRequest request)
    {
        return new OrderFingerprint(OrderKinds.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);
    }

    public static OrderDraft ToDraft(this PlacementOrderRequest request)
    {
        return new OrderDraft(OrderKinds.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);
    }
}
