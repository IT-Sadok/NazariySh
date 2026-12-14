using CompanyManagement.Application.Models.Deliveries;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class DeliveryRepository(CompanyDbContext db) : Repository<DeliveryRecord>(db), IDeliveryRepository
{
    public async Task<IReadOnlyList<DeliveryRecord>> GetAllAsync(DeliveriesQueryRequest request, CancellationToken cancellationToken)
    {
        return await db.Deliveries.AsNoTracking()
            .Where(d => d.BrandId == request.BrandId)
            .WhereIf(request.From is not null, d => d.Date >= request.From)
            .WhereIf(request.To is not null, d => d.Date <= request.To)
            .WhereIf(request.SupplierId is not null, d => d.SupplierId == request.SupplierId)
            .WhereIf(request.CampaignId is not null, d => d.CampaignId == request.CampaignId)
            .OrderBy(d => d.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> SumCostByBrandAsync(int brandId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        return await db.Deliveries
            .Where(d => d.BrandId == brandId && d.Date >= from && d.Date <= to)
            .SumAsync(d => d.Cost, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<int, decimal>> SumCostByPosAsync(IReadOnlyCollection<int> poIds, CancellationToken cancellationToken)
    {
        return await db.PurchaseOrders
            .Where(p => poIds.Contains(p.Id))
            .Select(p => new
            {
                p.Id,
                Delivered = db.Deliveries
                    .Where(d => d.BrandId == p.BrandId && d.Date >= p.StartDate && d.Date <= p.EndDate)
                    .Sum(d => d.Cost)
            })
            .ToDictionaryAsync(x => x.Id, x => x.Delivered, cancellationToken);
    }

    public async Task<IReadOnlyList<DeliveryRecord>> GetByCampaignAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.Deliveries.AsNoTracking()
            .Where(d => d.CampaignId == campaignId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return await db.Deliveries
            .AnyAsync(d => d.CampaignId == campaignId && d.SupplierId == supplierId, cancellationToken);
    }
}
