using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class BrandRepository(CompanyDbContext db) : IBrandRepository
{
    public async Task<IReadOnlyList<Brand>> GetAllAsync(DateOnly? withActivePoOn, CancellationToken cancellationToken)
    {
        var brands = db.Brands.AsNoTracking();

        if (withActivePoOn is { } date)
        {
            brands = brands.Where(b => db.PurchaseOrders.Any(p => p.BrandId == b.Id && p.StartDate <= date && p.EndDate >= date));
        }

        return await brands.OrderBy(b => b.Id).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActiveBrandResponse>> GetActiveAsync(
        DateOnly today,
        IReadOnlyCollection<int> brandIds,
        CancellationToken cancellationToken)
    {
        var rows = await db.Brands.AsNoTracking()
            .Where(b => brandIds.Contains(b.Id))
            .Join(
                db.PurchaseOrders.AsNoTracking().Where(p => p.StartDate <= today && p.EndDate >= today),
                b => b.Id,
                p => p.BrandId,
                (b, p) => new { Brand = b, Po = p })
            .OrderBy(x => x.Brand.Id)
            .ThenBy(x => x.Po.Id)
            .Select(x => new ActiveBrandResponse(x.Brand.Id, x.Brand.Name, x.Po.Id, x.Po.StartDate, x.Po.EndDate, x.Po.Currency))
            .ToListAsync(cancellationToken);

        return rows.DistinctBy(r => r.BrandId).ToList();
    }

    public async Task<IReadOnlyList<Brand>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        return await db.Brands.AsNoTracking()
            .Where(b => b.ClientId == clientId)
            .OrderBy(b => b.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetIdsByClientsAsync(IReadOnlyCollection<int> clientIds, CancellationToken cancellationToken)
    {
        return await db.Brands.AsNoTracking()
            .Where(b => clientIds.Contains(b.ClientId))
            .OrderBy(b => b.Id)
            .Select(b => b.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Brand?> FindAsync(int brandId, CancellationToken cancellationToken)
    {
        return await db.Brands.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == brandId, cancellationToken);
    }
}
