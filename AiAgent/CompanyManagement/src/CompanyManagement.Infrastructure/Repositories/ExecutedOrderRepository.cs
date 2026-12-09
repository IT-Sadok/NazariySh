using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class ExecutedOrderRepository(CompanyDbContext db) : IExecutedOrderRepository
{
    public async Task<ExecutedOrder?> FindByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken)
    {
        return await db.ExecutedOrders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdempotencyKey == idempotencyKey, cancellationToken);
    }

    public async Task<ExecutedOrder?> GetByIdAsync(int orderId, CancellationToken cancellationToken)
    {
        return await db.ExecutedOrders.AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
    }

    public async Task<IReadOnlyList<ExecutedOrder>> GetAllAsync(int? brandId, CancellationToken cancellationToken)
    {
        var orders = db.ExecutedOrders.AsNoTracking();

        if (brandId is not null)
        {
            orders = orders.Where(o => o.BrandId == brandId);
        }

        return await orders.OrderBy(o => o.Id).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExecutedOrder>> GetPlacementOrdersByCampaignAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.ExecutedOrders
            .AsNoTracking()
            .Where(o => o.CampaignId == campaignId && o.Kind == OrderKinds.PlacementOrder)
            .ToListAsync(cancellationToken);
    }

    public void Add(ExecutedOrder order)
    {
        db.ExecutedOrders.Add(order);
    }
}
