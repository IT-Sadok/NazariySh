using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Validation;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class PlacementOrderService(
    ICampaignService campaigns,
    ISupplierService suppliers,
    IOrderLedger ledger) : IPlacementOrderService
{
    public async Task<OrderResult> OrderAsync(PlacementOrderRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        var fingerprint = new OrderFingerprint(
            OrderKinds.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);

        return await ledger.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            var campaign = await campaigns.GetForBrandAsync(request.CampaignId, request.BrandId, cancellationToken);
            await suppliers.EnsurePlacementExistsAsync(request.PlacementId, cancellationToken);

            var remaining = await campaigns.GetRemainingBudgetAsync(campaign.Id, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, remaining);

            return new OrderDraft(OrderKinds.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);
        }, cancellationToken);
    }
}
