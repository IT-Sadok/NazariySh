using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IDeliveryRepository
{
    Task<IReadOnlyList<DeliveryRecord>> GetAllAsync(DeliveriesQueryRequest request, CancellationToken cancellationToken);

    Task<decimal> SumCostByBrandAsync(int brandId, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    Task<IReadOnlyList<DeliveryRecord>> GetByCampaignAsync(int campaignId, CancellationToken cancellationToken);

    Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken);
}
