using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class SupplierRepository(CompanyDbContext db) : ISupplierRepository
{
    public async Task<IReadOnlyList<Supplier>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Suppliers.AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Supplier?> FindAsync(int supplierId, CancellationToken cancellationToken)
    {
        return await db.Suppliers.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == supplierId, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int supplierId, CancellationToken cancellationToken)
    {
        return await db.Suppliers.AnyAsync(s => s.Id == supplierId, cancellationToken);
    }
}
