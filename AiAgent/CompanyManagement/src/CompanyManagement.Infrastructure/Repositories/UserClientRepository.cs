using CompanyManagement.Application.Repositories;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class UserClientRepository(CompanyDbContext db) : IUserClientRepository
{
    public async Task<IReadOnlyList<int>> GetClientIdsAsync(string userId, CancellationToken cancellationToken)
    {
        return await db.UserClients.AsNoTracking()
            .Where(u => u.UserId == userId)
            .OrderBy(u => u.ClientId)
            .Select(u => u.ClientId)
            .ToListAsync(cancellationToken);
    }
}
