using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class RefreshTokenRepository(CompanyDbContext db, TimeProvider clock) : IRefreshTokenRepository
{
    public void Add(RefreshToken token)
    {
        db.RefreshTokens.Add(token);
    }

    public async Task<RefreshToken?> FindByTokenAsync(string token, CancellationToken cancellationToken)
    {
        return await db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token, cancellationToken);
    }

    public async Task RevokeAllForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;

        await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.RevokedAt, now), cancellationToken);
    }
}
