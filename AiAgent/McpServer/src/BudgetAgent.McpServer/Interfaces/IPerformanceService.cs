using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IPerformanceService
{
    Task<SupplierPerformanceResult> GetSupplierPerformanceAsync(PerformanceRequest request, CancellationToken ct);

    Task<PlacementPerformanceResult> GetPlacementPerformanceAsync(PerformanceRequest request, CancellationToken ct);

    Task<CampaignEffectivenessResult> GetCampaignEffectivenessAsync(CampaignModel campaign, CancellationToken ct);
}
