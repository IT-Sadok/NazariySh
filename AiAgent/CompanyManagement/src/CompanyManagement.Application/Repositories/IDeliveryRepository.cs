using CompanyManagement.Application.Models.Deliveries;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IDeliveryRepository : IRepository<DeliveryRecord>
{
    Task<IReadOnlyList<DeliveryRecord>> GetAllAsync(DeliveriesQueryRequest request, CancellationToken cancellationToken);

    Task<decimal> SumCostByBrandAsync(int brandId, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<int, decimal>> SumCostByPosAsync(IReadOnlyCollection<int> poIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<DeliveryRecord>> GetByCampaignAsync(int campaignId, CancellationToken cancellationToken);

    Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken);
}
