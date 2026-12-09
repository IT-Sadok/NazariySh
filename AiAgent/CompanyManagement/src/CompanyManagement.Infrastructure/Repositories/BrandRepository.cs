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
