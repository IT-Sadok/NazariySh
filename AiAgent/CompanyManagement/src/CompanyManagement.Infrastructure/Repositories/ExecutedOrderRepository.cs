using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Domain.Enums;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class ExecutedOrderRepository(CompanyDbContext db) : Repository<ExecutedOrder>(db), IExecutedOrderRepository
{
    // Transaction-scoped advisory lock key: every order execution takes the same one, so they run one at a time across all API instances.
    private const long OrderExecutionLockKey = 1;

    public async Task<ExecutedOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken)
    {
        return await db.ExecutedOrders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public async Task<IReadOnlyList<ExecutedOrder>> GetAllAsync(OrdersQueryRequest request, CancellationToken cancellationToken)
    {
        return await db.ExecutedOrders.AsNoTracking()
            .WhereIf(request.BrandId is not null, o => o.BrandId == request.BrandId)
            .OrderBy(o => o.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExecutedOrder>> GetPlacementOrdersByCampaignAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.ExecutedOrders.AsNoTracking()
            .Where(o => o.CampaignId == campaignId && o.Kind == OrderKind.PlacementOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task LockForExecutionAsync(CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({OrderExecutionLockKey})", cancellationToken);
    }
}
