using CompanyManagement.Application.Models.Brands;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class BrandRepository(CompanyDbContext db) : Repository<Brand>(db), IBrandRepository
{
    public async Task<IReadOnlyList<BrandResponse>> GetAllAsync(BrandsQueryRequest request, DateOnly today, CancellationToken cancellationToken)
    {
        var brandIds = request.BrandIds ?? [];

        return await db.Brands.AsNoTracking()
            .WhereIf(brandIds.Length > 0, b => brandIds.Contains(b.Id))
            .WhereIf(request.ClientId is not null, b => b.ClientId == request.ClientId)
            .Select(b => new
            {
                Brand = b,
                Po = db.PurchaseOrders
                    .Where(p => p.BrandId == b.Id && p.StartDate <= today && p.EndDate >= today)
                    .OrderBy(p => p.Id)
                    .FirstOrDefault()
            })
            .WhereIf(request.Active, x => x.Po != null)
            .OrderBy(x => x.Brand.Id)
            .Select(x => new BrandResponse(
                x.Brand.Id,
                x.Brand.Name,
                x.Brand.ClientId,
                (int?)x.Po!.Id,
                (DateOnly?)x.Po.StartDate,
                (DateOnly?)x.Po.EndDate,
                x.Po.Currency))
            .ToListAsync(cancellationToken);
    }

    public async Task<BrandResponse?> GetByIdAsync(int brandId, DateOnly today, CancellationToken cancellationToken)
    {
        return await db.Brands.AsNoTracking()
            .Where(b => b.Id == brandId)
            .Select(b => new
            {
                Brand = b,
                Po = db.PurchaseOrders
                    .Where(p => p.BrandId == b.Id && p.StartDate <= today && p.EndDate >= today)
                    .OrderBy(p => p.Id)
                    .FirstOrDefault()
            })
            .Select(x => new BrandResponse(
                x.Brand.Id,
                x.Brand.Name,
                x.Brand.ClientId,
                (int?)x.Po!.Id,
                (DateOnly?)x.Po.StartDate,
                (DateOnly?)x.Po.EndDate,
                x.Po.Currency))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetIdsByClientsAsync(ICollection<int> clientIds, CancellationToken cancellationToken)
    {
        return await db.Brands.AsNoTracking()
            .Where(b => clientIds.Contains(b.ClientId))
            .OrderBy(b => b.Id)
            .Select(b => b.Id)
            .ToListAsync(cancellationToken);
    }
}
