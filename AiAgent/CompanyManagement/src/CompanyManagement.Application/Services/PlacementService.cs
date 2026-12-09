using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class PlacementService(IPlacementRepository placementRepository) : IPlacementService
{
    public async Task<IReadOnlyList<PlacementResponse>> GetAllAsync(int? supplierId, CancellationToken cancellationToken)
    {
        var all = await placementRepository.GetAllAsync(supplierId, cancellationToken);
        return all.Select(PlacementResponse.From).ToList();
    }

    public async Task<PlacementResponse> GetByIdAsync(int placementId, CancellationToken cancellationToken)
    {
        var placement = await placementRepository.FindAsync(placementId, cancellationToken)
            ?? throw new NotFoundException($"Placement '{placementId}' was not found.");

        return PlacementResponse.From(placement);
    }

    public async Task EnsureExistsAsync(int placementId, CancellationToken cancellationToken)
    {
        if (!await placementRepository.ExistsAsync(placementId, cancellationToken))
        {
            throw new NotFoundException($"Placement '{placementId}' was not found.");
        }
    }
}
