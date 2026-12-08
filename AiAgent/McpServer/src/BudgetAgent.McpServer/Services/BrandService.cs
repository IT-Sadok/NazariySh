using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Services;

public class BrandService(ICompanyApiClient companyApi, ISnapshotService snapshots, ITimeProvider clock) : IBrandService
{
    public async Task<ActiveBrandsResult> GetActiveBrandsAsync(IReadOnlySet<int> accessibleBrandIds, CancellationToken ct)
    {
        var brands = (await companyApi.GetActiveBrandsAsync(ct)).Where(b => accessibleBrandIds.Contains(b.Id));

        var items = new List<ActiveBrand>();
        foreach (var brand in brands)
        {
            var po = await snapshots.FindActivePoAsync(brand.Id, ct);
            if (po is null)
            {
                continue;
            }

            items.Add(new ActiveBrand(brand.Id, brand.Name, po.Id, po.StartDate, po.EndDate, po.Currency));
        }

        return new ActiveBrandsResult(items, items.Count, clock.UtcNow);
    }
}
