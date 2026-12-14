using BudgetAgent.Application.Models.Execution;

namespace BudgetAgent.Application.Execution;

public interface ICompanyOrderGateway
{
    Task<PlacedOrder> IncreaseCampaignBudgetAsync(
        IncreaseBudgetRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<PlacedOrder> OrderPlacementAsync(
        PlacementOrderRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<PlacedOrder> SwitchSupplierAsync(
        SupplierSwitchRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken);
}
