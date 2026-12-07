namespace CompanyManagement.Application.Interfaces;

public interface IUserAccessService
{
    Task<IReadOnlyList<int>> GetClientIdsAsync(string userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetBrandIdsAsync(string userId, CancellationToken cancellationToken);
}
