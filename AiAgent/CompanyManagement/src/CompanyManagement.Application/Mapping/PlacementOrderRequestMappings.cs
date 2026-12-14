using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Domain.Enums;

namespace CompanyManagement.Application.Mapping;

public static class PlacementOrderRequestMappings
{
    public static OrderFingerprint ToFingerprint(this PlacementOrderRequest request)
    {
        return new OrderFingerprint(OrderKind.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);
    }

    public static OrderDraft ToDraft(this PlacementOrderRequest request)
    {
        return new OrderDraft(OrderKind.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);
    }
}
