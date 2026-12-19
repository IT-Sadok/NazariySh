using CompanyManagement.Api.Models;
using CompanyManagement.Application.Models.Orders;

namespace CompanyManagement.Api.Mapping;

public static class PlacementOrderModelMappings
{
    public static PlacementOrderRequest ToRequest(this PlacementOrderModel model, int campaignId)
    {
        return new PlacementOrderRequest(model.BrandId, campaignId, model.PlacementId, model.Amount, model.Currency);
    }
}
