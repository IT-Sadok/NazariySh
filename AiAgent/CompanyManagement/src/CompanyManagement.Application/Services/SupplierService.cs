using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Exceptions;

namespace CompanyManagement.Application.Services;

public class SupplierService(ISupplierRepository suppliers, IPlacementRepository placements) : ISupplierService
{
    public async Task<IReadOnlyList<SupplierResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var all = await suppliers.GetAllAsync(cancellationToken);
        return all.Select(SupplierResponse.From).ToList();
    }

    public async Task<SupplierResponse> GetByIdAsync(int supplierId, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.FindAsync(supplierId, cancellationToken)
            ?? throw new NotFoundException($"Supplier '{supplierId}' was not found.");

        return SupplierResponse.From(supplier);
    }

    public async Task<IReadOnlyList<PlacementResponse>> GetPlacementsAsync(int? supplierId, CancellationToken cancellationToken)
    {
        var all = await placements.GetAllAsync(supplierId, cancellationToken);
        return all.Select(PlacementResponse.From).ToList();
    }

    public async Task<PlacementResponse> GetPlacementByIdAsync(int placementId, CancellationToken cancellationToken)
    {
        var placement = await placements.FindAsync(placementId, cancellationToken)
            ?? throw new NotFoundException($"Placement '{placementId}' was not found.");

        return PlacementResponse.From(placement);
    }

    public async Task EnsurePlacementExistsAsync(int placementId, CancellationToken cancellationToken)
    {
        if (!await placements.ExistsAsync(placementId, cancellationToken))
        {
            throw new NotFoundException($"Placement '{placementId}' was not found.");
        }
    }
}
