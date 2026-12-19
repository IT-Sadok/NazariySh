using CompanyManagement.Common.Pagination;
using CompanyManagement.Application.Models.Clients;

namespace CompanyManagement.Application.Interfaces;

public interface IClientService
{
    Task<PagedList<ClientResponse>> GetAllPagedAsync(ClientsQueryRequest request, CancellationToken cancellationToken);

    Task<ClientResponse> GetByIdAsync(int clientId, CancellationToken cancellationToken);

    Task EnsureExistsAsync(int clientId, CancellationToken cancellationToken);
}
