using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IBrandService
{
    Task<ActiveBrandsResult> GetActiveBrandsAsync(ICollection<int> accessibleBrandIds, CancellationToken ct);
}
