using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class DeliveryRepository(CompanyDbContext db) : IDeliveryRepository
{
    public async Task<IReadOnlyList<DeliveryRecord>> GetAllAsync(DeliveriesQueryRequest request, CancellationToken cancellationToken)
    {
        var deliveries = db.Deliveries.AsNoTracking().Where(d => d.BrandId == request.BrandId);

        if (request.From is not null)
        {
            deliveries = deliveries.Where(d => d.Date >= request.From);
        }

        if (request.To is not null)
        {
            deliveries = deliveries.Where(d => d.Date <= request.To);
        }

        if (request.SupplierId is not null)
        {
            deliveries = deliveries.Where(d => d.SupplierId == request.SupplierId);
        }

        if (request.CampaignId is not null)
        {
            deliveries = deliveries.Where(d => d.CampaignId == request.CampaignId);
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
