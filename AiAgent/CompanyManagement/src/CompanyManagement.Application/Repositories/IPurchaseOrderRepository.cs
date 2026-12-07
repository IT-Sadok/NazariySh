using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IPurchaseOrderRepository
{
    Task<PurchaseOrder?> FindAsync(int poId, CancellationToken cancellationToken);

    Task<PurchaseOrder?> FindForUpdateAsync(int poId, CancellationToken cancellationToken);

    Task<PurchaseOrder?> FindActiveForUpdateAsync(int brandId, DateOnly today, CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseOrder>> GetByBrandAsync(int brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseOrder>> GetByClientAsync(int clientId, CancellationToken cancellationToken);
}
