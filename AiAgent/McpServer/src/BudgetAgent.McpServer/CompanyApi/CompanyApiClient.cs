using System.Net;
using System.Net.Http.Json;
using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.CompanyApi;

public class CompanyApiClient(HttpClient httpClient) : ICompanyApiClient
{
    public Task<BrandDto?> GetBrandAsync(int brandId, CancellationToken ct)
    {
        return GetOrNullAsync<BrandDto>($"brands/{brandId}", ct);
    }

    public async Task<IReadOnlyList<BrandDto>> GetActiveBrandsAsync(CancellationToken ct)
    {
        return await GetListAsync<BrandDto>("brands?active=true", ct);
    }

    public async Task<IReadOnlyList<PurchaseOrderDto>> GetPurchaseOrdersAsync(int brandId, CancellationToken ct)
    {
        return await GetListAsync<PurchaseOrderDto>($"brands/{brandId}/purchase-orders", ct);
    }

    public Task<PurchaseOrderDto?> GetPurchaseOrderAsync(int poId, CancellationToken ct)
    {
        return GetOrNullAsync<PurchaseOrderDto>($"purchase-orders/{poId}", ct);
    }

    public async Task<IReadOnlyList<CampaignDto>> GetCampaignsAsync(int brandId, CancellationToken ct)
    {
        return await GetListAsync<CampaignDto>($"brands/{brandId}/campaigns", ct);
    }

    public Task<CampaignDto?> GetCampaignAsync(int campaignId, CancellationToken ct)
    {
        return GetOrNullAsync<CampaignDto>($"campaigns/{campaignId}", ct);
    }

    public async Task<IReadOnlyList<DeliveryDto>> GetDeliveriesAsync(int brandId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        return await GetListAsync<DeliveryDto>($"brands/{brandId}/deliveries?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}", ct);
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetInvoicesAsync(int brandId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        return await GetListAsync<InvoiceDto>($"brands/{brandId}/invoices?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}", ct);
    }

    public async Task<IReadOnlyList<ExecutedOrderDto>> GetOrdersAsync(int brandId, CancellationToken ct)
    {
        return await GetListAsync<ExecutedOrderDto>($"orders?brandId={brandId}", ct);
    }

    public async Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync(CancellationToken ct)
    {
        return await GetListAsync<SupplierDto>("suppliers", ct);
    }

    public async Task<IReadOnlyList<PlacementDto>> GetPlacementsAsync(int? supplierId, CancellationToken ct)
    {
        return await GetListAsync<PlacementDto>(supplierId is null ? "placements" : $"placements?supplierId={supplierId}", ct);
    }

    public async Task<IReadOnlySet<int>> GetUserBrandsAsync(string userId, CancellationToken ct)
    {
        return (await GetListAsync<int>($"users/{Uri.EscapeDataString(userId)}/brands", ct)).ToHashSet();
    }

    private async Task<List<T>> GetListAsync<T>(string path, CancellationToken ct)
    {
        return await httpClient.GetFromJsonAsync<List<T>>(path, ct) ?? [];
    }

    private async Task<T?> GetOrNullAsync<T>(string path, CancellationToken ct)
        where T : class
    {
        using var response = await httpClient.GetAsync(path, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(ct);
    }
}
