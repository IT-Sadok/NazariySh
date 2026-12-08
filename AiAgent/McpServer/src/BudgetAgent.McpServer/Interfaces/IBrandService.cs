using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IBrandService
{
    Task<ActiveBrandsResult> GetActiveBrandsAsync(IReadOnlySet<int> accessibleBrandIds, CancellationToken ct);
}
