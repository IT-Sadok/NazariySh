using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;

namespace CompanyManagement.Application.Services;

public class DeliveryService(IDeliveryRepository deliveries) : IDeliveryService
{
    public async Task<IReadOnlyList<DeliveryResponse>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var byBrand = await deliveries.GetByBrandAsync(brandId, from, to, cancellationToken);
        return byBrand.Select(DeliveryResponse.From).ToList();
    }
}
