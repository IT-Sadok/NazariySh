namespace BudgetAgent.Application.Execution;

public interface ICompanyOrderGateway
{
    Task<PlacedOrder> IncreaseCampaignBudgetAsync(
        int campaignId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<PlacedOrder> OrderPlacementAsync(
        int brandId,
        int campaignId,
        int placementId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<PlacedOrder> SwitchSupplierAsync(
        int brandId,
        int campaignId,
        int fromSupplierId,
        int toSupplierId,
        decimal amount,
        string currency,
        string idempotencyKey,
        CancellationToken cancellationToken);
}
