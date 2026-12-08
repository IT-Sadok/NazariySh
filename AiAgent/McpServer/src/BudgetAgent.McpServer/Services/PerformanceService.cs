using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Mappers;
using BudgetAgent.McpServer.Metrics;
using BudgetAgent.McpServer.Models;
using BudgetAgent.McpServer.Tools;
using BudgetAgent.McpServer.CompanyApi;

namespace BudgetAgent.McpServer.Services;

public class PerformanceService(ICompanyApiClient companyApi, ISnapshotService snapshots, ITimeProvider clock) : IPerformanceService
{
    public async Task<SupplierPerformanceResult> GetSupplierPerformanceAsync(
        int brandId,
        int supplierId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken ct)
    {
        var po = await snapshots.GetActivePoAsync(brandId, ct);
        var start = from ?? po.StartDate;
        var end = to ?? clock.Today;

        var supplier = (await companyApi.GetSuppliersAsync(ct)).FirstOrDefault(s => s.Id == supplierId)
            ?? throw ToolErrors.NotFound($"Supplier '{supplierId}' was not found.");
        var facts = (await companyApi.GetDeliveriesAsync(brandId, start, end, ct))
            .Where(d => d.SupplierId == supplierId)
            .Select(d => d.ToFact())
            .ToList();

        return new SupplierPerformanceResult(
            brandId,
            po.Currency,
            start,
            end,
            EffectivenessCalculator.Calculate(supplier.Id, supplier.Name, facts),
            supplier.Notes,
            clock.UtcNow);
    }

    public async Task<PlacementPerformanceResult> GetPlacementPerformanceAsync(
        int brandId,
        int supplierId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken ct)
    {
        var po = await snapshots.GetActivePoAsync(brandId, ct);
        var start = from ?? po.StartDate;
        var end = to ?? clock.Today;

        var placements = await companyApi.GetPlacementsAsync(supplierId, ct);
        var deliveries = (await companyApi.GetDeliveriesAsync(brandId, start, end, ct))
            .Where(d => d.SupplierId == supplierId)
            .ToList();

        var items = placements
            .Select(p => new PlacementPerformanceItem(
                p.Id,
                p.Cpm,
                EffectivenessCalculator.Calculate(p.Id, p.Name, deliveries.Where(d => d.PlacementId == p.Id).Select(d => d.ToFact()).ToList())))
            .ToList();

        return new PlacementPerformanceResult(brandId, supplierId, po.Currency, start, end, items, clock.UtcNow);
    }

    public async Task<CampaignEffectivenessResult> GetCampaignEffectivenessAsync(CampaignDto campaign, CancellationToken ct)
    {
        var yesterday = clock.Today.AddDays(-1);
        var end = yesterday < campaign.EndDate ? yesterday : campaign.EndDate;
        var facts = (await companyApi.GetDeliveriesAsync(campaign.BrandId, campaign.StartDate, end, ct))
            .Where(d => d.CampaignId == campaign.Id)
            .Select(d => d.ToFact())
            .ToList();

        var totalDays = campaign.EndDate.DayNumber - campaign.StartDate.DayNumber + 1;
        var elapsed = Math.Clamp(end.DayNumber - campaign.StartDate.DayNumber + 1, 0, totalDays);
        var plannedToDate = totalDays > 0 ? campaign.TargetImpressions * elapsed / totalDays : 0;

        return new CampaignEffectivenessResult(
            campaign.Id,
            campaign.BrandId,
            campaign.Currency,
            campaign.Budget,
            campaign.TargetImpressions,
            plannedToDate,
            EffectivenessCalculator.Calculate(campaign.Id, campaign.Name, facts, plannedToDate),
            clock.UtcNow);
    }
}
