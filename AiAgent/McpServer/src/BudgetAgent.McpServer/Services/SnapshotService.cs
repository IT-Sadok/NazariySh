using BudgetAgent.McpServer.Metrics;
using BudgetAgent.McpServer.Metrics.Models;
using BudgetAgent.McpServer.Models;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Mappers;
using BudgetAgent.McpServer.Tools;
using Microsoft.Extensions.Options;
using BudgetAgent.McpServer.Options;
using BudgetAgent.McpServer.CompanyApi;

namespace BudgetAgent.McpServer.Services;

public class SnapshotService(
    ICompanyApiClient companyApi,
    IOptions<MetricsOptions> metricsOptions,
    ITimeProvider clock) : ISnapshotService
{
    public async Task<PurchaseOrderDto?> FindActivePoAsync(int brandId, CancellationToken ct)
    {
        var pos = await companyApi.GetPurchaseOrdersAsync(brandId, ct);
        var today = clock.Today;
        return pos.FirstOrDefault(p => p.StartDate <= today && p.EndDate >= today);
    }

    public async Task<PurchaseOrderDto> GetActivePoAsync(int brandId, CancellationToken ct)
    {
        return await FindActivePoAsync(brandId, ct)
            ?? throw ToolErrors.NotFound($"Brand '{brandId}' has no active PO.");
    }

    public async Task<BudgetSnapshot> GetSnapshotAsync(int brandId, CancellationToken ct)
    {
        var brand = await companyApi.GetBrandAsync(brandId, ct)
            ?? throw ToolErrors.NotFound($"Brand '{brandId}' was not found.");

        var po = await GetActivePoAsync(brandId, ct);

        var campaigns = (await companyApi.GetCampaignsAsync(brandId, ct)).Where(c => c.PoId == po.Id).ToList();
        var deliveries = await companyApi.GetDeliveriesAsync(brandId, po.StartDate, po.EndDate, ct);
        var invoices = await companyApi.GetInvoicesAsync(brandId, po.StartDate, po.EndDate, ct);
        var suppliers = await companyApi.GetSuppliersAsync(ct);
        var orders = await companyApi.GetOrdersAsync(brandId, ct);

        var input = new SnapshotInput
        {
            BrandId = brand.Id,
            BrandName = brand.Name,
            PoId = po.Id,
            Currency = po.Currency,
            PoStart = po.StartDate,
            PoEnd = po.EndDate,
            PoTotal = po.Total,
            MixedCurrency = po.Lines.Any(l => !string.Equals(l.Currency, po.Currency, StringComparison.OrdinalIgnoreCase)),
            Campaigns = campaigns
                .Select(c => new CampaignInput(c.Id, c.Name, c.Budget, CommittedFor(orders, deliveries, c.Id)))
                .ToList(),
            Suppliers = suppliers.Select(s => new SupplierInput(s.Id, s.Name)).ToList(),
            Deliveries = deliveries
                .Where(d => campaigns.Any(c => c.Id == d.CampaignId))
                .Select(d => d.ToFact())
                .ToList(),
            Invoiced = invoices.Where(i => i.PoId == po.Id).Sum(i => i.Amount),
            LastSyncedAt = po.LastSyncedAt
        };

        return new MetricsCalculator(metricsOptions.Value).Calculate(input, clock.UtcNow);
    }

    // A placement order stays committed until that placement has delivered its amount after the order date. A supplier switch only moves budget, so it commits nothing.
    private static decimal CommittedFor(IReadOnlyList<ExecutedOrderDto> orders, IReadOnlyList<DeliveryDto> deliveries, int campaignId)
    {
        return orders
            .Where(o => o.CampaignId == campaignId && o.Kind == "PlacementOrder" && o.PlacementId is not null)
            .GroupBy(o => o.PlacementId!.Value)
            .Sum(placement =>
            {
                var orderedOn = DateOnly.FromDateTime(placement.Min(o => o.CreatedAt).UtcDateTime);
                var deliveredSince = deliveries
                    .Where(d => d.CampaignId == campaignId && d.PlacementId == placement.Key && d.Date > orderedOn)
                    .Sum(d => d.Cost);

                return Math.Max(0m, placement.Sum(o => o.Amount) - deliveredSince);
            });
    }
}
