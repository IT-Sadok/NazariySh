using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.CompanyApi;

public interface ICompanyApiClient
{
    Task<BrandModel?> GetBrandAsync(int brandId, CancellationToken ct);

    Task<IReadOnlyList<BrandModel>> GetActiveBrandsAsync(ICollection<int> brandIds, CancellationToken ct);

    Task<IReadOnlyList<PurchaseOrderModel>> GetPurchaseOrdersAsync(int brandId, CancellationToken ct);

    Task<PurchaseOrderModel?> GetPurchaseOrderAsync(int poId, CancellationToken ct);

    Task<IReadOnlyList<CampaignModel>> GetCampaignsAsync(int brandId, CancellationToken ct);

    Task<CampaignModel?> GetCampaignAsync(int campaignId, CancellationToken ct);

    Task<IReadOnlyList<DeliveryModel>> GetDeliveriesAsync(int brandId, DeliveriesQueryRequest query, CancellationToken ct);

    Task<bool> HasDeliveriesAsync(int campaignId, int supplierId, CancellationToken ct);

    Task<InvoicePageModel> GetInvoicesAsync(int brandId, InvoicesQueryRequest query, CancellationToken ct);

    Task<decimal> GetInvoicedTotalAsync(PurchaseOrderModel po, CancellationToken ct);

    Task<IReadOnlyList<ExecutedOrderModel>> GetOrdersAsync(int brandId, CancellationToken ct);

    Task<IReadOnlyList<SupplierModel>> GetSuppliersAsync(ICollection<int> supplierIds, CancellationToken ct);

    Task<SupplierModel?> GetSupplierAsync(int supplierId, CancellationToken ct);

    Task<IReadOnlyList<PlacementModel>> GetPlacementsAsync(int supplierId, CancellationToken ct);

    Task<PlacementModel?> GetPlacementAsync(int placementId, CancellationToken ct);

    Task<IReadOnlySet<int>> GetUserBrandsAsync(string userId, CancellationToken ct);
}
