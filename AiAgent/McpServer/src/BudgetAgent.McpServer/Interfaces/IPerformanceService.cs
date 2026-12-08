using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IPerformanceService
{
    Task<SupplierPerformanceResult> GetSupplierPerformanceAsync(
        int brandId,
        int supplierId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken ct);

    Task<PlacementPerformanceResult> GetPlacementPerformanceAsync(
        int brandId,
        int supplierId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken ct);

    Task<CampaignEffectivenessResult> GetCampaignEffectivenessAsync(CampaignDto campaign, CancellationToken ct);
}
