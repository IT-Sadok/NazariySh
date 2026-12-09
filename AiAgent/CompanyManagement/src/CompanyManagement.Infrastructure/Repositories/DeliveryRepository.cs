using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class DeliveryRepository(CompanyDbContext db) : IDeliveryRepository
{
    public async Task<IReadOnlyList<DeliveryRecord>> GetByBrandAsync(int brandId, DeliveriesRequest filter, CancellationToken cancellationToken)
    {
        var deliveries = db.Deliveries.AsNoTracking().Where(d => d.BrandId == brandId);

        if (filter.From is not null)
        {
            deliveries = deliveries.Where(d => d.Date >= filter.From);
        }

        if (filter.To is not null)
        {
            deliveries = deliveries.Where(d => d.Date <= filter.To);
        }

        if (filter.SupplierId is not null)
        {
            deliveries = deliveries.Where(d => d.SupplierId == filter.SupplierId);
        }

        if (filter.CampaignId is not null)
        {
            deliveries = deliveries.Where(d => d.CampaignId == filter.CampaignId);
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
