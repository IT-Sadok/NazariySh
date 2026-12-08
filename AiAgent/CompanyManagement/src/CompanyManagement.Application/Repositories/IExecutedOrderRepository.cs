using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IExecutedOrderRepository
{
    Task<ExecutedOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task<ExecutedOrder?> GetByIdAsync(int orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutedOrder>> GetAllAsync(int? brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutedOrder>> GetPlacementOrdersByCampaignAsync(int campaignId, CancellationToken cancellationToken);

    void Add(ExecutedOrder order);
}
