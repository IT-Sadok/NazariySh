using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Infrastructure.CompanyApi.Models;

namespace BudgetAgent.Infrastructure.Mapping;

public static class PlacementOrderModelMappings
{
    public static PlacementOrderModel ToModel(this PlacementOrderRequest request)
    {
        return new PlacementOrderModel(request.BrandId, request.PlacementId, request.Amount, request.Currency);
    }
}
