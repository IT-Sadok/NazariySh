using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IRefreshTokenRepository
{
    void Add(RefreshToken token);

    Task<RefreshToken?> FindByTokenAsync(string token, CancellationToken cancellationToken);

    Task RevokeAllForUserAsync(Guid userId, CancellationToken cancellationToken);
}
