using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
{
    Task<PurchaseOrder?> FindForUpdateAsync(int poId, CancellationToken cancellationToken);

    Task<PurchaseOrder?> FindActiveForUpdateAsync(int brandId, DateOnly today, CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseOrder>> GetAllAsync(PurchaseOrdersQueryRequest request, CancellationToken cancellationToken);
}
