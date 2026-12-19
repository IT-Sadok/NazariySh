using CompanyManagement.Application.Models.Suppliers;

namespace CompanyManagement.Application.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierResponse>> GetAllAsync(SuppliersQueryRequest request, CancellationToken cancellationToken);

    Task<SupplierResponse> GetByIdAsync(int supplierId, CancellationToken cancellationToken);
}
