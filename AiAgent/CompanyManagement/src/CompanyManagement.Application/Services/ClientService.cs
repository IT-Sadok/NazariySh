using CompanyManagement.Application.Models.Clients;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Pagination;

namespace CompanyManagement.Application.Services;

public class ClientService(IClientRepository clientRepository) : IClientService
{
    public async Task<PagedList<ClientResponse>> GetAllPagedAsync(ClientsQueryRequest request, CancellationToken cancellationToken)
    {
        var clients = await clientRepository.GetAllPagedAsync(request, cancellationToken);

        return new PagedList<ClientResponse>(
            clients.Items.Select(c => c.ToResponse()).ToList(),
            clients.TotalCount,
            clients.PageNumber,
            clients.PageSize);
    }

    public async Task<ClientResponse> GetByIdAsync(int clientId, CancellationToken cancellationToken)
    {
        var client = await clientRepository.GetByIdAsync(clientId, cancellationToken)
            ?? throw new NotFoundException($"Client '{clientId}' was not found.");

        return client.ToResponse();
    }

    public async Task EnsureExistsAsync(int clientId, CancellationToken cancellationToken)
    {
        if (!await clientRepository.ExistsAsync(clientId, cancellationToken))
        {
            throw new NotFoundException($"Client '{clientId}' was not found.");
        }
    }
}
