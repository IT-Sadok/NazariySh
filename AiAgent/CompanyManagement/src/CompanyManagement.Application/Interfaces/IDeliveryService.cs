using CompanyManagement.Application.DTOs.Deliveries;

namespace CompanyManagement.Application.Interfaces;

public interface IDeliveryService
{
    Task<IReadOnlyList<DeliveryResponse>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken);
}
