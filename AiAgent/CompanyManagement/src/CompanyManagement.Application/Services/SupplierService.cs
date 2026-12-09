using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class SupplierService(ISupplierRepository supplierRepository) : ISupplierService
{
    public async Task<IReadOnlyList<SupplierResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var all = await supplierRepository.GetAllAsync(cancellationToken);
        return all.Select(SupplierResponse.From).ToList();
    }

    public async Task<SupplierResponse> GetByIdAsync(int supplierId, CancellationToken cancellationToken)
    {
        var supplier = await supplierRepository.FindAsync(supplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier '{supplierId}' was not found.");

        return SupplierResponse.From(supplier);
    }
}
