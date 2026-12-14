using CompanyManagement.Application.Models.Placements;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class PlacementService(IPlacementRepository placementRepository) : IPlacementService
{
    public async Task<IReadOnlyList<PlacementResponse>> GetAllAsync(PlacementsQueryRequest request, CancellationToken cancellationToken)
    {
        var all = await placementRepository.GetAllAsync(request, cancellationToken);
        return all.Select(x => x.ToResponse()).ToList();
    }

    public async Task<PlacementResponse> GetByIdAsync(int placementId, CancellationToken cancellationToken)
    {
        var placement = await placementRepository.GetByIdAsync(placementId, cancellationToken)
            ?? throw new NotFoundException($"Placement '{placementId}' was not found.");

        return placement.ToResponse();
    }

    public async Task EnsureExistsAsync(int placementId, CancellationToken cancellationToken)
    {
        if (!await placementRepository.ExistsAsync(placementId, cancellationToken))
        {
            throw new NotFoundException($"Placement '{placementId}' was not found.");
        }
    }
}
