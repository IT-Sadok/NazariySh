using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;
using CompanyManagement.Common.Time;

namespace BudgetAgent.McpServer.Services;

public class BrandService(ICompanyApiClient companyApi, ITimeProvider clock) : IBrandService
{
    public async Task<ActiveBrandsResult> GetActiveBrandsAsync(ICollection<int> accessibleBrandIds, CancellationToken ct)
    {
        var brands = await companyApi.GetActiveBrandsAsync(accessibleBrandIds, ct);

        var items = brands
            .Select(b => new ActiveBrand(b.Id, b.Name, b.PoId!.Value, b.PoStart!.Value, b.PoEnd!.Value, b.Currency!))
            .ToList();

        return new ActiveBrandsResult(items, items.Count, clock.UtcNow);
    }
}
