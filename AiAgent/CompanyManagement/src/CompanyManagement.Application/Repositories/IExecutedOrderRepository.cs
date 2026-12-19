using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IExecutedOrderRepository : IRepository<ExecutedOrder>
{
    Task<ExecutedOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutedOrder>> GetAllAsync(OrdersQueryRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutedOrder>> GetPlacementOrdersByCampaignAsync(int campaignId, CancellationToken cancellationToken);

    void Add(ExecutedOrder order);

    Task LockForExecutionAsync(CancellationToken cancellationToken);
}
