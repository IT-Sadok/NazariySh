using CompanyManagement.Application.Models.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface IPlacementOrderService
{
    Task<OrderResult> OrderAsync(PlacementOrderRequest request, string idempotencyKey, CancellationToken cancellationToken);
}
