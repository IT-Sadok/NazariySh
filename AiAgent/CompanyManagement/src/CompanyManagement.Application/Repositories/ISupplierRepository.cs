using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface ISupplierRepository
{
    Task<IReadOnlyList<Supplier>> GetAllAsync(CancellationToken cancellationToken);

    Task<Supplier?> FindAsync(int supplierId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int supplierId, CancellationToken cancellationToken);
}
