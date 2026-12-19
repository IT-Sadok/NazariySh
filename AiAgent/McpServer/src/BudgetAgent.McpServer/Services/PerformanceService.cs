using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Mapping;
using BudgetAgent.McpServer.Metrics;
using BudgetAgent.McpServer.Models;
using BudgetAgent.McpServer.Tools;
using BudgetAgent.McpServer.CompanyApi;
using CompanyManagement.Common.Time;

namespace BudgetAgent.McpServer.Services;

public class PerformanceService(
    ICompanyApiClient companyApi,
    ISnapshotService snapshots,
    IEffectivenessCalculator effectivenessCalculator,
    ITimeProvider clock) : IPerformanceService
{
    public async Task<SupplierPerformanceResult> GetSupplierPerformanceAsync(PerformanceRequest request, CancellationToken ct)
    {
        var po = await snapshots.GetActivePoAsync(request.BrandId, ct);
        var start = request.From ?? po.StartDate;
        var end = request.To ?? clock.Today;

        var supplier = await companyApi.GetSupplierAsync(request.SupplierId, ct)
            ?? throw ToolErrors.NotFound($"Supplier '{request.SupplierId}' was not found.");

        var facts = (await companyApi.GetDeliveriesAsync(request.BrandId, new DeliveriesQueryRequest(start, end, SupplierId: request.SupplierId), ct))
            .Select(d => d.ToFact())
            .ToList();

        return new SupplierPerformanceResult(
            request.BrandId,
            po.Currency,
            start,
            end,
            effectivenessCalculator.Calculate(supplier.Id, supplier.Name, facts),
            supplier.Notes,
            clock.UtcNow);
    }

    public async Task<PlacementPerformanceResult> GetPlacementPerformanceAsync(PerformanceRequest request, CancellationToken ct)
    {
        var po = await snapshots.GetActivePoAsync(request.BrandId, ct);
        var start = request.From ?? po.StartDate;
        var end = request.To ?? clock.Today;

        var placements = await companyApi.GetPlacementsAsync(request.SupplierId, ct);
        var deliveries = await companyApi.GetDeliveriesAsync(request.BrandId, new DeliveriesQueryRequest(start, end, SupplierId: request.SupplierId), ct);

        var items = placements
            .Select(p => new PlacementPerformanceItem(
                p.Id,
                p.Cpm,
                effectivenessCalculator.Calculate(p.Id, p.Name, deliveries.Where(d => d.PlacementId == p.Id).Select(d => d.ToFact()).ToList())))
            .ToList();

        return new PlacementPerformanceResult(request.BrandId, request.SupplierId, po.Currency, start, end, items, clock.UtcNow);
    }

    public async Task<CampaignEffectivenessResult> GetCampaignEffectivenessAsync(CampaignModel campaign, CancellationToken ct)
    {
        var yesterday = clock.Today.AddDays(-1);
        var end = yesterday < campaign.EndDate ? yesterday : campaign.EndDate;
        var facts = (await companyApi.GetDeliveriesAsync(campaign.BrandId, new DeliveriesQueryRequest(campaign.StartDate, end, CampaignId: campaign.Id), ct))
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
            effectivenessCalculator.Calculate(campaign.Id, campaign.Name, facts, plannedToDate),
            clock.UtcNow);
    }
}
