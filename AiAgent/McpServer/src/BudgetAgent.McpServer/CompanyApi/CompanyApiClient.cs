using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BudgetAgent.McpServer.CompanyApi.Models;
using CompanyManagement.Common.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

namespace BudgetAgent.McpServer.CompanyApi;

public class CompanyApiClient(HttpClient httpClient) : ICompanyApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public Task<BrandModel?> GetBrandAsync(int brandId, CancellationToken ct)
    {
        return GetOrNullAsync<BrandModel>($"brands/{brandId}", ct);
    }

    public async Task<IReadOnlyList<BrandModel>> GetActiveBrandsAsync(ICollection<int> brandIds, CancellationToken ct)
    {
        if (brandIds.Count == 0)
        {
            return [];
        }

        var query = new Dictionary<string, StringValues>
        {
            ["active"] = "true",
            ["brandIds"] = brandIds.Order().Select(id => id.ToString()).ToArray()
        };

        return await GetListAsync<BrandModel>(QueryHelpers.AddQueryString("brands", query), ct);
    }

    public async Task<IReadOnlyList<PurchaseOrderModel>> GetPurchaseOrdersAsync(int brandId, CancellationToken ct)
    {
        return await GetListAsync<PurchaseOrderModel>($"purchase-orders?brandId={brandId}", ct);
    }

    public Task<PurchaseOrderModel?> GetPurchaseOrderAsync(int poId, CancellationToken ct)
    {
        return GetOrNullAsync<PurchaseOrderModel>($"purchase-orders/{poId}", ct);
    }

    public async Task<IReadOnlyList<CampaignModel>> GetCampaignsAsync(int brandId, CancellationToken ct)
    {
        return await GetListAsync<CampaignModel>(QueryHelpers.AddQueryString("campaigns", "brandId", brandId.ToString()), ct);
    }

    public Task<CampaignModel?> GetCampaignAsync(int campaignId, CancellationToken ct)
    {
        return GetOrNullAsync<CampaignModel>($"campaigns/{campaignId}", ct);
    }

    public async Task<IReadOnlyList<DeliveryModel>> GetDeliveriesAsync(int brandId, DeliveriesQueryRequest query, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["brandId"] = brandId.ToString(),
            ["from"] = query.From.ToString("yyyy-MM-dd"),
            ["to"] = query.To.ToString("yyyy-MM-dd"),
            ["supplierId"] = query.SupplierId?.ToString(),
            ["campaignId"] = query.CampaignId?.ToString()
        };

        return await GetListAsync<DeliveryModel>(QueryHelpers.AddQueryString("deliveries", parameters), ct);
    }

    public async Task<bool> HasDeliveriesAsync(int campaignId, int supplierId, CancellationToken ct)
    {
        return await httpClient.GetFromJsonAsync<bool>($"campaigns/{campaignId}/suppliers/{supplierId}/has-deliveries", JsonOptions, ct);
    }

    public async Task<InvoicePageModel> GetInvoicesAsync(int brandId, InvoicesQueryRequest query, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?>
        {
            ["brandId"] = brandId.ToString(),
            ["from"] = query.From.ToString("yyyy-MM-dd"),
            ["to"] = query.To.ToString("yyyy-MM-dd"),
            ["poId"] = query.PoId?.ToString(),
            ["pageNumber"] = query.PageNumber.ToString(),
            ["pageSize"] = query.PageSize.ToString()
        };

        var path = QueryHelpers.AddQueryString("invoices", parameters);
        return await httpClient.GetFromJsonAsync<InvoicePageModel>(path, JsonOptions, ct)
            ?? throw new InvalidOperationException("The Company API returned an empty invoice page.");
    }

    public async Task<decimal> GetInvoicedTotalAsync(PurchaseOrderModel po, CancellationToken ct)
    {
        var page = await GetInvoicesAsync(po.BrandId, new InvoicesQueryRequest { From = po.StartDate, To = po.EndDate, PoId = po.Id, PageSize = 1 }, ct);
        return page.TotalAmount;
    }

    public async Task<IReadOnlyList<ExecutedOrderModel>> GetOrdersAsync(int brandId, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?> { ["brandId"] = brandId.ToString() };

        return await GetListAsync<ExecutedOrderModel>(QueryHelpers.AddQueryString("orders", parameters), ct);
    }

    public async Task<IReadOnlyList<SupplierModel>> GetSuppliersAsync(ICollection<int> supplierIds, CancellationToken ct)
    {
        if (supplierIds.Count == 0)
        {
            return [];
        }

        var query = new Dictionary<string, StringValues>
        {
            ["supplierIds"] = supplierIds.Order().Select(id => id.ToString()).ToArray()
        };

        return await GetListAsync<SupplierModel>(QueryHelpers.AddQueryString("suppliers", query), ct);
    }

    public Task<SupplierModel?> GetSupplierAsync(int supplierId, CancellationToken ct)
    {
        return GetOrNullAsync<SupplierModel>($"suppliers/{supplierId}", ct);
    }

    public async Task<IReadOnlyList<PlacementModel>> GetPlacementsAsync(int supplierId, CancellationToken ct)
    {
        var parameters = new Dictionary<string, string?> { ["supplierId"] = supplierId.ToString() };

        return await GetListAsync<PlacementModel>(QueryHelpers.AddQueryString("placements", parameters), ct);
    }

    public Task<PlacementModel?> GetPlacementAsync(int placementId, CancellationToken ct)
    {
        return GetOrNullAsync<PlacementModel>($"placements/{placementId}", ct);
    }

    public async Task<IReadOnlySet<int>> GetUserBrandsAsync(string userId, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "users/me/brands");
        request.Headers.Add(UserHeader.Name, userId);

        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var brandIds = await response.Content.ReadFromJsonAsync<List<int>>(JsonOptions, ct) ?? [];
        return brandIds.ToHashSet();
    }

    private async Task<List<T>> GetListAsync<T>(string path, CancellationToken ct)
    {
        return await httpClient.GetFromJsonAsync<List<T>>(path, JsonOptions, ct) ?? [];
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
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
    }
}
