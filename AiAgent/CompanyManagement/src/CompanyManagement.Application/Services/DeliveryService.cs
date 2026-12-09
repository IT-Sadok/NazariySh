using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;

namespace CompanyManagement.Application.Services;

public class DeliveryService(IDeliveryRepository deliveries) : IDeliveryService
{
    public async Task<IReadOnlyList<DeliveryResponse>> GetByBrandAsync(int brandId, DeliveriesRequest filter, CancellationToken cancellationToken)
    {
        var byBrand = await deliveries.GetByBrandAsync(brandId, filter, cancellationToken);
        return byBrand.Select(DeliveryResponse.From).ToList();
    }

    public async Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return await deliveries.ExistsForCampaignSupplierAsync(campaignId, supplierId, cancellationToken);
    }
}
