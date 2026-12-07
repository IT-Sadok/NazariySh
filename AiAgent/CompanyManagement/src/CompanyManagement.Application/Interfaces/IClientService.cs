using CompanyManagement.Application.DTOs.Clients;

namespace CompanyManagement.Application.Interfaces;

public interface IClientService
{
    Task<IReadOnlyList<ClientResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<ClientResponse> GetByIdAsync(int clientId, CancellationToken cancellationToken);

    Task EnsureExistsAsync(int clientId, CancellationToken cancellationToken);
}
