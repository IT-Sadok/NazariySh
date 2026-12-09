using CompanyManagement.Application.DTOs.Clients;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class ClientService(IClientRepository clientRepository) : IClientService
{
    public async Task<IReadOnlyList<ClientResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var all = await clientRepository.GetAllAsync(cancellationToken);
        return all.Select(ClientResponse.From).ToList();
    }

    public async Task<ClientResponse> GetByIdAsync(int clientId, CancellationToken cancellationToken)
    {
        var client = await clientRepository.FindAsync(clientId, cancellationToken)
            ?? throw new NotFoundException($"Client '{clientId}' was not found.");

        return ClientResponse.From(client);
    }

    public async Task EnsureExistsAsync(int clientId, CancellationToken cancellationToken)
    {
        if (!await clientRepository.ExistsAsync(clientId, cancellationToken))
        {
            throw new NotFoundException($"Client '{clientId}' was not found.");
        }
    }
}
