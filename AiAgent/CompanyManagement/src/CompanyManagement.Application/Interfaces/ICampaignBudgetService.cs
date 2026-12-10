using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface ICampaignBudgetService
{
    Task<OrderResult> IncreaseBudgetAsync(BudgetIncreaseRequest request, string idempotencyKey, CancellationToken cancellationToken);
}
