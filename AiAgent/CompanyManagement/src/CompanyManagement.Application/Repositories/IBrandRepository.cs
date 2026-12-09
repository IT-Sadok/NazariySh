using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IBrandRepository
{
    Task<IReadOnlyList<Brand>> GetAllAsync(DateOnly? withActivePoOn, CancellationToken cancellationToken);

    Task<IReadOnlyList<ActiveBrandResponse>> GetActiveAsync(DateOnly today, IReadOnlyCollection<int> brandIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<Brand>> GetByClientAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetIdsByClientsAsync(IReadOnlyCollection<int> clientIds, CancellationToken cancellationToken);

    Task<Brand?> FindAsync(int brandId, CancellationToken cancellationToken);
}
