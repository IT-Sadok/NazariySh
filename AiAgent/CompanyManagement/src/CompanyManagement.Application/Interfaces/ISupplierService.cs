using CompanyManagement.Application.DTOs.Suppliers;

namespace CompanyManagement.Application.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<SupplierResponse> GetByIdAsync(int supplierId, CancellationToken cancellationToken);
}
