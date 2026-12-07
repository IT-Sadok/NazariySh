using CompanyManagement.Application.DTOs.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface IOrderLedger
{
    Task<OrderResult> ExecuteAsync(string idempotencyKey, OrderFingerprint request, Func<Task<OrderDraft>> placeOrder, CancellationToken cancellationToken);

    Task<ExecutedOrderResponse> GetByIdAsync(int orderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ExecutedOrderResponse>> GetAllAsync(int? brandId, CancellationToken cancellationToken);
}
