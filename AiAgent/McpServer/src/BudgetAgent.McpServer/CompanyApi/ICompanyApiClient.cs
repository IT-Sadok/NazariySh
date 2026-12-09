using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.CompanyApi;

public interface ICompanyApiClient
{
    Task<BrandDto?> GetBrandAsync(int brandId, CancellationToken ct);

    Task<IReadOnlyList<ActiveBrandDto>> GetActiveBrandsAsync(IReadOnlySet<int> brandIds, CancellationToken ct);

    Task<IReadOnlyList<PurchaseOrderDto>> GetPurchaseOrdersAsync(int brandId, CancellationToken ct);

    Task<PurchaseOrderDto?> GetPurchaseOrderAsync(int poId, CancellationToken ct);

    Task<IReadOnlyList<CampaignDto>> GetCampaignsAsync(int brandId, CancellationToken ct);

    Task<CampaignDto?> GetCampaignAsync(int campaignId, CancellationToken ct);

    Task<IReadOnlyList<DeliveryDto>> GetDeliveriesAsync(int brandId, DeliveryQuery query, CancellationToken ct);

    Task<bool> HasDeliveriesAsync(int campaignId, int supplierId, CancellationToken ct);

    Task<InvoicePageDto> GetInvoicesAsync(int brandId, InvoicesQuery query, CancellationToken ct);

    Task<decimal> GetInvoicedTotalAsync(int brandId, int poId, DateOnly from, DateOnly to, CancellationToken ct);

    Task<IReadOnlyList<ExecutedOrderDto>> GetOrdersAsync(int brandId, CancellationToken ct);

    Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync(CancellationToken ct);

    Task<SupplierDto?> GetSupplierAsync(int supplierId, CancellationToken ct);

    Task<IReadOnlyList<PlacementDto>> GetPlacementsAsync(int supplierId, CancellationToken ct);

    Task<PlacementDto?> GetPlacementAsync(int placementId, CancellationToken ct);

    Task<IReadOnlySet<int>> GetUserBrandsAsync(string userId, CancellationToken ct);
}
