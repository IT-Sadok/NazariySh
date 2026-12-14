using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Application.Repositories;
using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BudgetAgent.Infrastructure.Repositories;

public class ProposalRepository(BudgetAgentDbContext db) : IProposalRepository
{
    private const int ExecutionLockNamespace = 1;

    private static readonly ProposalStatus[] ActiveStatuses
        = Enum.GetValues<ProposalStatus>().Where(ProposalLifecycle.IsActive).ToArray();

    public async Task<bool> TryAddAsync(Proposal proposal, CancellationToken cancellationToken)
    {
        var entry = db.Proposals.Add(proposal);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            entry.State = EntityState.Detached;
            return false;
        }
    }

    public async Task<Proposal?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await db.Proposals.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Proposal?> GetDetailsAsync(int id, CancellationToken cancellationToken)
    {
        return await db.Proposals.AsNoTracking()
            .Include(p => p.Evaluation)
            .Include(p => p.Confidence)
            .Include(p => p.Snapshot).ThenInclude(s => s.Suppliers)
            .Include(p => p.Snapshot).ThenInclude(s => s.Campaigns)
            .Include(p => p.History.OrderBy(h => h.Id))
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Proposal?> FindActiveAsync(string idempotencyKey, CancellationToken cancellationToken)
    {
        return await db.Proposals.AsNoTracking()
            .Where(p => p.IdempotencyKey == idempotencyKey && ActiveStatuses.Contains(p.Status))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Proposal>> GetAllAsync(
        ProposalsQueryRequest request,
        IReadOnlyCollection<int> brandIds,
        CancellationToken cancellationToken)
    {
        var query = db.Proposals.AsNoTracking().Where(p => brandIds.Contains(p.BrandId));

        if (request.Status is not null)
        {
            query = query.Where(p => p.Status == request.Status);
        }

        if (request.BrandId is not null)
        {
            query = query.Where(p => p.BrandId == request.BrandId);
        }

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Proposal>> GetExpiredPendingAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        return await db.Proposals
            .Where(p => p.Status == ProposalStatus.PendingApproval && p.ExpiresAt <= now)
            .ToListAsync(cancellationToken);
    }

    public async Task<DecisionHistory> GetDecisionHistoryAsync(int brandId, ActionType type, CancellationToken cancellationToken)
    {
        var transitions = db.ProposalTransitionHistories.AsNoTracking()
            .Join(
                db.Proposals.Where(p => p.BrandId == brandId && p.ActionType == type),
                h => h.ProposalId,
                p => p.Id,
                (h, _) => h);

        var accepted = await transitions
            .Where(h => h.To == ProposalStatus.Accepted)
            .Select(h => h.ProposalId)
            .Distinct()
            .CountAsync(cancellationToken);

        var rejected = await transitions
            .Where(h => h.To == ProposalStatus.Rejected)
            .Select(h => h.ProposalId)
            .Distinct()
            .CountAsync(cancellationToken);

        return new DecisionHistory(accepted, rejected);
    }

    public async Task LockBrandForExecutionAsync(int brandId, CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock({ExecutionLockNamespace}, {brandId})",
            cancellationToken);
    }
}
