using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Validation;
using CompanyManagement.Common.Exceptions;
using FluentValidation;

namespace CompanyManagement.Application.Services;

public class CampaignBudgetService(
    ICampaignRepository campaignRepository,
    IPoBalanceService poBalanceService,
    IOrderService orderService,
    IValidator<BudgetIncreaseRequest> requestValidator) : ICampaignBudgetService
{
    public async Task<OrderResult> IncreaseBudgetAsync(BudgetIncreaseRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var fingerprint = request.ToFingerprint();

        return await orderService.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            // Loaded for update on purpose: the order service saves the new budget together with the order.
            var campaign = await campaignRepository.FindForUpdateAsync(request.CampaignId, cancellationToken)
                ?? throw new NotFoundException($"Campaign '{request.CampaignId}' was not found.");

            var balance = await poBalanceService.GetAsync(campaign.PoId, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, balance.Unallocated);

            campaign.Budget += request.Amount;
            return request.ToDraft(campaign.BrandId);
        }, cancellationToken);
    }
}
