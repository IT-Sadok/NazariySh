using CompanyManagement.Application.DTOs.PurchaseOrders;

namespace CompanyManagement.Application.Interfaces;

public interface IPurchaseOrderService
{
    Task<PurchaseOrderResponse> GetByIdAsync(int poId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseOrderResponse>> GetAllAsync(PurchaseOrdersQueryRequest request, CancellationToken cancellationToken);

    Task AddLineAsync(PoChangeRequest request, CancellationToken cancellationToken);
}
