using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class PlacementRepository(CompanyDbContext db) : IPlacementRepository
{
    public async Task<IReadOnlyList<Placement>> GetAllAsync(int? supplierId, CancellationToken cancellationToken)
    {
        var placements = db.Placements.AsNoTracking();

        if (supplierId is not null)
        {
            placements = placements.Where(p => p.SupplierId == supplierId);
        }

        return await placements.OrderBy(p => p.Id).ToListAsync(cancellationToken);
    }

    public async Task<Placement?> FindAsync(int placementId, CancellationToken cancellationToken)
    {
        return await db.Placements.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == placementId, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int placementId, CancellationToken cancellationToken)
    {
        return await db.Placements.AnyAsync(p => p.Id == placementId, cancellationToken);
    }
}
