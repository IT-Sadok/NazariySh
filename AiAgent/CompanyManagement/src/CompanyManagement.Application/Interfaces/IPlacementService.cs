using CompanyManagement.Application.DTOs.Suppliers;

namespace CompanyManagement.Application.Interfaces;

public interface IPlacementService
{
    Task<IReadOnlyList<PlacementResponse>> GetAllAsync(int? supplierId, CancellationToken cancellationToken);

    Task<PlacementResponse> GetByIdAsync(int placementId, CancellationToken cancellationToken);

    Task EnsureExistsAsync(int placementId, CancellationToken cancellationToken);
}
