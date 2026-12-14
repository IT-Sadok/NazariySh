using CompanyManagement.Application.Models.Deliveries;

namespace CompanyManagement.Application.Interfaces;

public interface IDeliveryService
{
    Task<IReadOnlyList<DeliveryResponse>> GetAllAsync(DeliveriesQueryRequest request, CancellationToken cancellationToken);

    Task<bool> ExistsForCampaignSupplierAsync(int campaignId, int supplierId, CancellationToken cancellationToken);
}
