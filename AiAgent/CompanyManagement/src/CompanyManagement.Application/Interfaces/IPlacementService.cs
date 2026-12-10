using CompanyManagement.Application.DTOs.Placements;

namespace CompanyManagement.Application.Interfaces;

public interface IPlacementService
{
    Task<IReadOnlyList<PlacementResponse>> GetAllAsync(PlacementsQueryRequest request, CancellationToken cancellationToken);

    Task<PlacementResponse> GetByIdAsync(int placementId, CancellationToken cancellationToken);

    Task EnsureExistsAsync(int placementId, CancellationToken cancellationToken);
}
