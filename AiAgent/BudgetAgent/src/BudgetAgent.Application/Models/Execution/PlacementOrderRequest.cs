using BudgetAgent.Application.Common;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Models.Execution;

public record PlacementOrderRequest(int BrandId, int CampaignId, int PlacementId, decimal Amount, string Currency)
{
    public static PlacementOrderRequest From(ProposedAction action)
    {
        return new PlacementOrderRequest(
            action.BrandId,
            RequestGuard.RequiredId(action.CampaignId),
            RequestGuard.RequiredId(action.PlacementId),
            action.Amount,
            action.Currency);
    }
}
