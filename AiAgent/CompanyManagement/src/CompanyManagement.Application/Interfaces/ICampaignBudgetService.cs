using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Application.Models.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface ICampaignBudgetService
{
    Task<OrderResult> IncreaseBudgetAsync(BudgetIncreaseRequest request, string idempotencyKey, CancellationToken cancellationToken);
}
