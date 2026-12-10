using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface ISupplierRepository : IRepository<Supplier>
{
    Task<IReadOnlyList<Supplier>> GetAllAsync(SuppliersQueryRequest request, CancellationToken cancellationToken);
}
