using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class CampaignRepository(CompanyDbContext db) : Repository<Campaign>(db), ICampaignRepository
{
    public async Task<Campaign?> FindForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == campaignId && c.BrandId == brandId, cancellationToken);
    }

    public async Task<Campaign?> FindForUpdateAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);
    }

    public async Task<IReadOnlyList<Campaign>> GetAllAsync(CampaignsQueryRequest request, CancellationToken cancellationToken)
    {
        return await db.Campaigns.AsNoTracking()
            .WhereIf(request.BrandId is not null, c => c.BrandId == request.BrandId)
            .WhereIf(request.ClientId is not null, c => c.ClientId == request.ClientId)
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> SumBudgetsByPoAsync(int poId, CancellationToken cancellationToken)
    {
        return await db.Campaigns
            .Where(c => c.PoId == poId)
            .SumAsync(c => c.Budget, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<int, decimal>> SumBudgetsByPosAsync(IReadOnlyCollection<int> poIds, CancellationToken cancellationToken)
    {
        return await db.Campaigns
            .Where(c => poIds.Contains(c.PoId))
            .GroupBy(c => c.PoId)
            .Select(g => new { PoId = g.Key, Total = g.Sum(c => c.Budget) })
            .ToDictionaryAsync(x => x.PoId, x => x.Total, cancellationToken);
    }
}
