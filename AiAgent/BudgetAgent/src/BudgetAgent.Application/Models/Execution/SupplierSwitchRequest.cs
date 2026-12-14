using BudgetAgent.Application.Common;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Models.Execution;

public record SupplierSwitchRequest(int BrandId, int CampaignId, int FromSupplierId, int ToSupplierId, decimal Amount, string Currency)
{
    public static SupplierSwitchRequest From(ProposedAction action)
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
