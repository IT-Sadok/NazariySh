using CompanyManagement.Application.Models.Clients;
using CompanyManagement.Common.Pagination;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IClientRepository : IRepository<Client>
{
    Task<PagedList<Client>> GetAllPagedAsync(ClientsQueryRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetAllIdsAsync(CancellationToken cancellationToken);
}
