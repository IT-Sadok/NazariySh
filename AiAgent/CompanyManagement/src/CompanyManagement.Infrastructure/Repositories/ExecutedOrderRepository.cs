using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class ExecutedOrderRepository(CompanyDbContext db) : Repository<ExecutedOrder>(db), IExecutedOrderRepository
{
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
            .Where(o => o.CampaignId == campaignId && o.Kind == OrderKinds.PlacementOrder)
            .ToListAsync(cancellationToken);
    }
}
