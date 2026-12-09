using CompanyManagement.Application.DTOs.Deliveries;

namespace CompanyManagement.Application.Interfaces;

public interface IDeliveryService
{
    Task<IReadOnlyList<DeliveryResponse>> GetByBrandAsync(int brandId, DeliveriesRequest filter, CancellationToken cancellationToken);

    Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken);
}
