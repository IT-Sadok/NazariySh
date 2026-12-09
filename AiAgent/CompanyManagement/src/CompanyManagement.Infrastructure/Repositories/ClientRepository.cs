using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class ClientRepository(CompanyDbContext db) : IClientRepository
{
    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Clients.AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetAllIdsAsync(CancellationToken cancellationToken)
    {
        return await db.Clients.AsNoTracking()
            .OrderBy(c => c.Id)
            .Select(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Client?> FindAsync(int clientId, CancellationToken cancellationToken)
    {
        return await db.Clients.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == clientId, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int clientId, CancellationToken cancellationToken)
    {
        return await db.Clients.AnyAsync(c => c.Id == clientId, cancellationToken);
    }
}
