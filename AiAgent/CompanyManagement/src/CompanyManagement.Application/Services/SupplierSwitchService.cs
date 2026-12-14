using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Validation;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;
using FluentValidation;

namespace CompanyManagement.Application.Services;

public class SupplierSwitchService(
    ICampaignService campaignService,
    ISupplierService supplierService,
    IDeliveryRepository deliveryRepository,
    IOrderService orderService,
    IValidator<SupplierSwitchRequest> requestValidator) : ISupplierSwitchService
{
    public async Task<OrderResult> SwitchAsync(SupplierSwitchRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var fingerprint = new OrderFingerprint(
            OrderKinds.SupplierSwitch, request.BrandId, request.CampaignId, null, request.FromSupplierId, request.ToSupplierId, request.Amount, request.Currency);

        return await orderService.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            var campaign = await campaignService.GetForBrandAsync(request.CampaignId, request.BrandId, cancellationToken);
            await supplierService.GetByIdAsync(request.FromSupplierId, cancellationToken);
            await supplierService.GetByIdAsync(request.ToSupplierId, cancellationToken);

            if (!await deliveryRepository.ExistsForCampaignSupplierAsync(campaign.Id, request.FromSupplierId, cancellationToken))
            {
                throw new ConflictException($"Supplier '{request.FromSupplierId}' has no deliveries on campaign '{campaign.Id}'.");
            }

            var remaining = await campaignService.GetRemainingBudgetAsync(campaign.Id, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, remaining);

            return new OrderDraft(OrderKinds.SupplierSwitch, request.BrandId, request.CampaignId, null, request.FromSupplierId, request.ToSupplierId, request.Amount, request.Currency);
        }, cancellationToken);
    }
}
