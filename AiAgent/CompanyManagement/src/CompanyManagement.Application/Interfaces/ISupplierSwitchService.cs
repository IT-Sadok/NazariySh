using CompanyManagement.Application.Models.Orders;

namespace CompanyManagement.Application.Interfaces;

public interface ISupplierSwitchService
{
    Task<OrderResult> SwitchAsync(SupplierSwitchRequest request, string idempotencyKey, CancellationToken cancellationToken);
}
