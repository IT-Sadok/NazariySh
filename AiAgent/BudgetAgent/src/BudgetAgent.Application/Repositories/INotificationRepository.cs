using BudgetAgent.Domain.Entities;

namespace BudgetAgent.Application.Repositories;

public interface INotificationRepository
{
    void Add(Notification notification);

    Task<IReadOnlyList<Notification>> GetAllAsync(
        int? brandId,
        IReadOnlyCollection<int> brandIds,
        CancellationToken cancellationToken);
}
