using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Entities;

namespace BudgetAgent.Application.Repositories;

public interface IProposalRepository
{
    Task<bool> TryAddAsync(Proposal proposal, CancellationToken cancellationToken);

    Task<Proposal?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Proposal?> GetDetailsAsync(int id, CancellationToken cancellationToken);

    Task<Proposal?> FindActiveAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task<IReadOnlyList<Proposal>> GetAllAsync(
        ProposalsQueryRequest request,
        IReadOnlyCollection<int> brandIds,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Proposal>> GetExpiredPendingAsync(DateTimeOffset now, CancellationToken cancellationToken);

    Task<DecisionHistory> GetDecisionHistoryAsync(int brandId, ActionType type, CancellationToken cancellationToken);

    Task LockBrandForExecutionAsync(int brandId, CancellationToken cancellationToken);
}
