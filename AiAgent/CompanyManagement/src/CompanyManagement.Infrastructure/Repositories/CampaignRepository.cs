using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class CampaignRepository(CompanyDbContext db) : ICampaignRepository
{
    public async Task<Campaign?> FindAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);
    }

    public async Task<Campaign?> FindForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == campaignId && c.BrandId == brandId, cancellationToken);
    }

    public async Task<Campaign?> FindForUpdateAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);
    }

    public async Task<IReadOnlyList<Campaign>> GetByBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.AsNoTracking()
            .Where(c => c.BrandId == brandId)
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Campaign>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        return await db.Campaigns.AsNoTracking()
            .Where(c => c.ClientId == clientId)
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> SumBudgetsByPoAsync(int poId, CancellationToken cancellationToken)
    {
        return await db.Campaigns
            .Where(c => c.PoId == poId)
            .SumAsync(c => c.Budget, cancellationToken);
    }
}
