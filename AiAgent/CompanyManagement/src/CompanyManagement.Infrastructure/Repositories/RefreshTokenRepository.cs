using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class RefreshTokenRepository(CompanyDbContext db, ITimeProvider clock) : IRefreshTokenRepository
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
        var now = clock.UtcNow.UtcDateTime;

        await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.RevokedAt, now), cancellationToken);
    }
}
