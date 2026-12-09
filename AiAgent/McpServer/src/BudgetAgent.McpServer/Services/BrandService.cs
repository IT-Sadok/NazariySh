using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;
using CompanyManagement.Common.Time;

namespace BudgetAgent.McpServer.Services;

public class BrandService(ICompanyApiClient companyApi, ITimeProvider clock) : IBrandService
{
    public async Task<ActiveBrandsResult> GetActiveBrandsAsync(IReadOnlySet<int> accessibleBrandIds, CancellationToken ct)
    {
        var brands = await companyApi.GetActiveBrandsAsync(accessibleBrandIds, ct);

        var items = brands
            .Select(b => new ActiveBrand(b.BrandId, b.BrandName, b.PoId, b.PoStart, b.PoEnd, b.Currency))
            .ToList();

        return new ActiveBrandsResult(items, items.Count, clock.UtcNow);
    }
}
