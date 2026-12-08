using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Budget;

public interface IBudgetDataReader
{
    Task<BudgetSnapshot> GetSnapshotAsync(int brandId, string userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> ListActiveBrandIdsAsync(string userId, CancellationToken cancellationToken);
}
