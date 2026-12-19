using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class PurchaseOrderRepository(CompanyDbContext db) : Repository<PurchaseOrder>(db), IPurchaseOrderRepository
{
    public override async Task<PurchaseOrder?> GetByIdAsync(int poId, CancellationToken cancellationToken)
    {
        return await WithLines().AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == poId, cancellationToken);
    }

    public async Task<PurchaseOrder?> FindForUpdateAsync(int poId, CancellationToken cancellationToken)
    {
        return await WithLines().FirstOrDefaultAsync(p => p.Id == poId, cancellationToken);
    }

    public async Task<PurchaseOrder?> FindActiveForUpdateAsync(int brandId, DateOnly today, CancellationToken cancellationToken)
    {
        return await WithLines().FirstOrDefaultAsync(
            p => p.BrandId == brandId && p.StartDate <= today && p.EndDate >= today,
            cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(PurchaseOrdersQueryRequest request, CancellationToken cancellationToken)
    {
        return await WithLines().AsNoTracking()
            .WhereIf(request.BrandId.HasValue, p => p.BrandId == request.BrandId)
            .WhereIf(request.ClientId.HasValue, p => p.ClientId == request.ClientId)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<PurchaseOrder> WithLines()
    {
        return db.PurchaseOrders.Include(p => p.Lines);
    }
}
