using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class PurchaseOrderRepository(CompanyDbContext db) : IPurchaseOrderRepository
{
    public async Task<PurchaseOrder?> FindAsync(int poId, CancellationToken cancellationToken)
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

    public async Task<IReadOnlyList<PurchaseOrder>> GetByBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        return await WithLines().AsNoTracking()
            .Where(p => p.BrandId == brandId)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseOrder>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        return await WithLines().AsNoTracking()
            .Where(p => p.ClientId == clientId)
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    private IQueryable<PurchaseOrder> WithLines()
    {
        return db.PurchaseOrders.Include(p => p.Lines);
    }
}
