using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Validation;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class SupplierSwitchService(
    ICampaignService campaigns,
    ISupplierService suppliers,
    IDeliveryRepository deliveries,
    IOrderLedger ledger) : ISupplierSwitchService
{
    public async Task<OrderResult> SwitchAsync(SupplierSwitchRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        var fingerprint = new OrderFingerprint(
            OrderKinds.SupplierSwitch, request.BrandId, request.CampaignId, null, request.FromSupplierId, request.ToSupplierId, request.Amount, request.Currency);

        return await ledger.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            if (request.FromSupplierId == request.ToSupplierId)
            {
                throw new ValidationException("FromSupplierId and ToSupplierId must be different.");
            }

            var campaign = await campaigns.GetForBrandAsync(request.CampaignId, request.BrandId, cancellationToken);
            await suppliers.GetByIdAsync(request.FromSupplierId, cancellationToken);
            await suppliers.GetByIdAsync(request.ToSupplierId, cancellationToken);

            if (!await deliveries.ExistsForCampaignSupplierAsync(campaign.Id, request.FromSupplierId, cancellationToken))
            {
                throw new ValidationException($"Supplier '{request.FromSupplierId}' has no deliveries on campaign '{campaign.Id}'.");
            }

            var remaining = await campaigns.GetRemainingBudgetAsync(campaign.Id, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, remaining);

            return new OrderDraft(OrderKinds.SupplierSwitch, request.BrandId, request.CampaignId, null, request.FromSupplierId, request.ToSupplierId, request.Amount, request.Currency);
        }, cancellationToken);
    }
}
