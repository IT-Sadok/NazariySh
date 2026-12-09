using CompanyManagement.Application.DTOs.Suppliers;

namespace CompanyManagement.Application.Interfaces;

public interface ISupplierService
{
    Task<IReadOnlyList<SupplierResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<SupplierResponse> GetByIdAsync(int supplierId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlacementResponse>> GetPlacementsAsync(int? supplierId, CancellationToken cancellationToken);

    Task<PlacementResponse> GetPlacementByIdAsync(int placementId, CancellationToken cancellationToken);

    Task EnsurePlacementExistsAsync(int placementId, CancellationToken cancellationToken);
}
