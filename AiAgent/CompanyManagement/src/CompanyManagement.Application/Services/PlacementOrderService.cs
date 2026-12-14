using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Validation;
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

        var fingerprint = request.ToFingerprint();

        return await orderService.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            var campaign = await campaignService.GetForBrandAsync(request.CampaignId, request.BrandId, cancellationToken);
            await placementService.EnsureExistsAsync(request.PlacementId, cancellationToken);

            var remaining = await campaignService.GetRemainingBudgetAsync(campaign.Id, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, remaining);

            return request.ToDraft();
        }, cancellationToken);
    }
}
