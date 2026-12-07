using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IClientRepository
{
    Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetAllIdsAsync(CancellationToken cancellationToken);

    Task<Client?> FindAsync(int clientId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int clientId, CancellationToken cancellationToken);
}
