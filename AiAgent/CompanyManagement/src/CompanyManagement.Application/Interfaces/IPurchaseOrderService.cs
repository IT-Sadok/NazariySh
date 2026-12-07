using CompanyManagement.Application.DTOs.PurchaseOrders;

namespace CompanyManagement.Application.Interfaces;

public interface IPurchaseOrderService
{
    Task<PurchaseOrderResponse> GetByIdAsync(int poId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseOrderResponse>> GetByBrandAsync(int brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseOrderResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken);

    Task AddLineAsync(int poId, PoChangeRequest request, CancellationToken cancellationToken);
}
