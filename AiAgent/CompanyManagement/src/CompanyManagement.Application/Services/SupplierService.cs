using CompanyManagement.Application.Models.Suppliers;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class SupplierService(ISupplierRepository supplierRepository) : ISupplierService
{
    public async Task<IReadOnlyList<SupplierResponse>> GetAllAsync(SuppliersQueryRequest request, CancellationToken cancellationToken)
    {
        var all = await supplierRepository.GetAllAsync(request, cancellationToken);
        return all.Select(x => x.ToResponse()).ToList();
    }

    public async Task<SupplierResponse> GetByIdAsync(int supplierId, CancellationToken cancellationToken)
    {
        var supplier = await supplierRepository.GetByIdAsync(supplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier '{supplierId}' was not found.");

        return supplier.ToResponse();
    }
}
