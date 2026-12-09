using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class DeliveryRepository(CompanyDbContext db) : IDeliveryRepository
{
    public async Task<IReadOnlyList<DeliveryRecord>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var deliveries = db.Deliveries.AsNoTracking().Where(d => d.BrandId == brandId);

        if (from is not null)
        {
            deliveries = deliveries.Where(d => d.Date >= from);
        }

        if (to is not null)
        {
            deliveries = deliveries.Where(d => d.Date <= to);
        }

        return await deliveries.OrderBy(d => d.Id).ToListAsync(cancellationToken);
    }

    public async Task<decimal> SumCostByBrandAsync(int brandId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        return await db.Deliveries
            .Where(d => d.BrandId == brandId && d.Date >= from && d.Date <= to)
            .SumAsync(d => d.Cost, cancellationToken);
    }

    public async Task<IReadOnlyList<DeliveryRecord>> GetByCampaignAsync(int campaignId, CancellationToken cancellationToken)
    {
        return await db.Deliveries.AsNoTracking()
            .Where(d => d.CampaignId == campaignId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return await db.Deliveries.AnyAsync(d => d.CampaignId == campaignId && d.SupplierId == supplierId, cancellationToken);
    }
}
