using CompanyManagement.Application.Models.Clients;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Pagination;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class ClientRepository(CompanyDbContext db) : Repository<Client>(db), IClientRepository
{
    public async Task<PagedList<Client>> GetAllPagedAsync(ClientsQueryRequest request, CancellationToken cancellationToken)
    {
        return await db.Clients.AsNoTracking()
            .OrderBy(c => c.Id)
            .PaginateAsync(request, cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetAllIdsAsync(CancellationToken cancellationToken)
    {
        return await db.Clients.AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);
    }
}
