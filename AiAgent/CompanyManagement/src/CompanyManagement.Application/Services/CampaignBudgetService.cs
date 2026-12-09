using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Validation;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Domain.Exceptions;

namespace CompanyManagement.Application.Services;

public class CampaignBudgetService(ICampaignRepository campaigns, IPoBalanceService balances, IOrderLedger ledger) : ICampaignBudgetService
{
    public async Task<OrderResult> IncreaseBudgetAsync(int campaignId, BudgetIncreaseRequest request, string idempotencyKey, CancellationToken cancellationToken)
    {
        var fingerprint = new OrderFingerprint(
            OrderKinds.BudgetIncrease, null, campaignId, null, null, null, request.Amount, request.Currency);

        return await ledger.ExecuteAsync(idempotencyKey, fingerprint, async () =>
        {
            // Loaded for update on purpose: the ledger saves the new budget together with the order.
            var campaign = await campaigns.FindForUpdateAsync(campaignId, cancellationToken)
                ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

            var balance = await balances.GetAsync(campaign.PoId, cancellationToken);
            SpendValidator.EnsureCanSpend(request.Amount, request.Currency, campaign.Currency, balance.Unallocated);

            campaign.Budget += request.Amount;
            return new OrderDraft(OrderKinds.BudgetIncrease, campaign.BrandId, campaign.Id, null, null, null, request.Amount, request.Currency);
        }, cancellationToken);
    }
}
