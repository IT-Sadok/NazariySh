using System.Net;
using System.Net.Http.Json;
using BudgetAgent.McpServer.CompanyApi.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

namespace BudgetAgent.McpServer.CompanyApi;

public class CompanyApiClient(HttpClient httpClient) : ICompanyApiClient
{
    public Task<BrandDto?> GetBrandAsync(int brandId, CancellationToken ct)
    {
        return GetOrNullAsync<BrandDto>($"brands/{brandId}", ct);
    }

    public async Task<IReadOnlyList<ActiveBrandDto>> GetActiveBrandsAsync(IReadOnlySet<int> brandIds, CancellationToken ct)
    {
        if (brandIds.Count == 0)
        {
            return [];
        }

        var query = new Dictionary<string, StringValues>
        {
            ["brandIds"] = brandIds.Order().Select(id => id.ToString()).ToArray()
        };

        return await GetListAsync<ActiveBrandDto>(QueryHelpers.AddQueryString("brands/active", query), ct);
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

    public async Task<IReadOnlyList<DeliveryDto>> GetDeliveriesAsync(int brandId, DeliveryQuery query, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["from"] = query.From.ToString("yyyy-MM-dd"),
            ["to"] = query.To.ToString("yyyy-MM-dd"),
            ["supplierId"] = query.SupplierId?.ToString(),
            ["campaignId"] = query.CampaignId?.ToString()
        };

        return await GetListAsync<DeliveryDto>(QueryHelpers.AddQueryString($"brands/{brandId}/deliveries", parameters), ct);
    }

    public async Task<bool> HasDeliveriesAsync(int campaignId, int supplierId, CancellationToken ct)
    {
        return await httpClient.GetFromJsonAsync<bool>($"campaigns/{campaignId}/suppliers/{supplierId}/has-deliveries", ct);
    }

    public async Task<InvoicePageDto> GetInvoicesAsync(int brandId, InvoicesQuery query, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["from"] = query.From.ToString("yyyy-MM-dd"),
            ["to"] = query.To.ToString("yyyy-MM-dd"),
            ["poId"] = query.PoId?.ToString(),
            ["pageNumber"] = query.Page.ToString(),
            ["pageSize"] = query.PageSize.ToString()
        };

        var path = QueryHelpers.AddQueryString($"brands/{brandId}/invoices", parameters);
        return await httpClient.GetFromJsonAsync<InvoicePageDto>(path, ct)
            ?? throw new InvalidOperationException("The Company API returned an empty invoice page.");
    }

    public async Task<decimal> GetInvoicedTotalAsync(int brandId, int poId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        var page = await GetInvoicesAsync(brandId, new InvoicesQuery(from, to, poId, PageSize: 1), ct);
        return page.TotalAmount;
    }

    public async Task<IReadOnlyList<ExecutedOrderDto>> GetOrdersAsync(int brandId, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?> { ["brandId"] = brandId.ToString() };

        return await GetListAsync<ExecutedOrderDto>(QueryHelpers.AddQueryString("orders", parameters), ct);
    }

    public async Task<IReadOnlyList<SupplierDto>> GetSuppliersAsync(CancellationToken ct)
    {
        return await GetListAsync<SupplierDto>("suppliers", ct);
    }

    public Task<SupplierDto?> GetSupplierAsync(int supplierId, CancellationToken ct)
    {
        return GetOrNullAsync<SupplierDto>($"suppliers/{supplierId}", ct);
    }

    public async Task<IReadOnlyList<PlacementDto>> GetPlacementsAsync(int supplierId, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?> { ["supplierId"] = supplierId.ToString() };

        return await GetListAsync<PlacementDto>(QueryHelpers.AddQueryString("placements", parameters), ct);
    }

    public Task<PlacementDto?> GetPlacementAsync(int placementId, CancellationToken ct)
    {
        return GetOrNullAsync<PlacementDto>($"placements/{placementId}", ct);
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
