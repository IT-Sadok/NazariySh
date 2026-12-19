using BudgetAgent.Application.Common;
using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Mapping;

public static class ProposedActionMappings
{
    public static IncreaseBudgetRequest ToIncreaseBudgetRequest(this ProposedAction action)
    {
        return new IncreaseBudgetRequest(
            RequestGuard.RequiredId(action.CampaignId),
            action.Amount,
            action.Currency);
    }

    public static PlacementOrderRequest ToPlacementOrderRequest(this ProposedAction action)
    {
        return new PlacementOrderRequest(
            action.BrandId,
            RequestGuard.RequiredId(action.CampaignId),
            RequestGuard.RequiredId(action.PlacementId),
            action.Amount,
            action.Currency);
    }

    public static SupplierSwitchRequest ToSupplierSwitchRequest(this ProposedAction action)
    {
        return new SupplierSwitchRequest(
            action.BrandId,
            RequestGuard.RequiredId(action.CampaignId),
            RequestGuard.RequiredId(action.FromSupplierId),
            RequestGuard.RequiredId(action.ToSupplierId),
            action.Amount,
            action.Currency);
    }
}
