using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Validation;
using CompanyManagement.Common.Exceptions;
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

        var fingerprint = request.ToFingerprint();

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

            return request.ToDraft();
        }, cancellationToken);
    }
}
