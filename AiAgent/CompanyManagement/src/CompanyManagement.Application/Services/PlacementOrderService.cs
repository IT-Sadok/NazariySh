using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Validation;
using CompanyManagement.Domain.Entities;
using FluentValidation;

namespace CompanyManagement.Application.Services;

public class PlacementOrderService(
    ICampaignService campaignService,
    IPlacementService placementService,
    IOrderService orderService,
    IValidator<PlacementOrderRequest> requestValidator) : IPlacementOrderService
{
    public async Task<OrderResult> OrderAsync(PlacementOrderRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var fingerprint = new OrderFingerprint(
            OrderKinds.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);

        return await orderService.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            var campaign = await campaignService.GetForBrandAsync(request.CampaignId, request.BrandId, cancellationToken);
            await placementService.EnsureExistsAsync(request.PlacementId, cancellationToken);

            var remaining = await campaignService.GetRemainingBudgetAsync(campaign.Id, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, remaining);

            return new OrderDraft(OrderKinds.PlacementOrder, request.BrandId, request.CampaignId, request.PlacementId, null, null, request.Amount, request.Currency);
        }, cancellationToken);
    }
}
