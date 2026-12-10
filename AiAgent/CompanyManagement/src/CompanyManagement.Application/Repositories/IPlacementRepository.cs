using CompanyManagement.Application.DTOs.Placements;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IPlacementRepository : IRepository<Placement>
{
    Task<IReadOnlyList<Placement>> GetAllAsync(PlacementsQueryRequest request, CancellationToken cancellationToken);
}
