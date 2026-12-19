using CompanyManagement.Application.Models.Placements;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class PlacementRepository(CompanyDbContext db) : Repository<Placement>(db), IPlacementRepository
{
    public async Task<IReadOnlyList<Placement>> GetAllAsync(PlacementsQueryRequest request, CancellationToken cancellationToken)
    {
        return await db.Placements.AsNoTracking()
            .WhereIf(request.SupplierId is not null, p => p.SupplierId == request.SupplierId)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }
}
