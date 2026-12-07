using CompanyManagement.Application.DTOs.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface ICampaignBudgetService
{
    Task<OrderResult> IncreaseBudgetAsync(int campaignId, BudgetIncreaseRequest request, string idempotencyKey, CancellationToken cancellationToken);
}
