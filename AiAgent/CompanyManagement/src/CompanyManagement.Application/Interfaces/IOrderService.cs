using CompanyManagement.Application.Models.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface IOrderService
{
    Task<OrderResult> ExecuteAsync(string idempotencyKey, OrderFingerprint request, Func<Task<OrderDraft>> placeOrder, CancellationToken cancellationToken);

    Task<ExecutedOrderResponse> GetByIdAsync(int orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutedOrderResponse>> GetAllAsync(OrdersQueryRequest request, CancellationToken cancellationToken);
}
