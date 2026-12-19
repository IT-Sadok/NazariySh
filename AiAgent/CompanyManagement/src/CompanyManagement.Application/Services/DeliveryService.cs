using CompanyManagement.Application.Models.Deliveries;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;

namespace CompanyManagement.Application.Services;

public class DeliveryService(IDeliveryRepository deliveryRepository) : IDeliveryService
{
    public async Task<IReadOnlyList<DeliveryResponse>> GetAllAsync(DeliveriesQueryRequest request, CancellationToken cancellationToken)
    {
        var deliveries = await deliveryRepository.GetAllAsync(request, cancellationToken);
        return deliveries.Select(x => x.ToResponse()).ToList();
    }

    public async Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return await deliveryRepository.ExistsForCampaignSupplierAsync(campaignId, supplierId, cancellationToken);
    }
}
