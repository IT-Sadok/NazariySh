using CompanyManagement.Application.Models.Suppliers;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class SupplierRepository(CompanyDbContext db) : Repository<Supplier>(db), ISupplierRepository
{
    public async Task<IReadOnlyList<Supplier>> GetAllAsync(SuppliersQueryRequest request, CancellationToken cancellationToken)
    {
        var supplierIds = request.SupplierIds ?? [];

        return await db.Suppliers.AsNoTracking()
            .WhereIf(supplierIds.Length > 0, s => supplierIds.Contains(s.Id))
            .OrderBy(s => s.Id)
            .ToListAsync(cancellationToken);
    }
}
