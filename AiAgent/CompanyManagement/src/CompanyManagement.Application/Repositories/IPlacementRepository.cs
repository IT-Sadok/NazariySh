using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IPlacementRepository
{
    Task<IReadOnlyList<Placement>> GetAllAsync(int? supplierId, CancellationToken cancellationToken);

    Task<Placement?> FindAsync(int placementId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int placementId, CancellationToken cancellationToken);
}
