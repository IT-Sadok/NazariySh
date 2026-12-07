namespace CompanyManagement.Application.Repositories;

public interface IUserClientRepository
{
    Task<IReadOnlyList<int>> GetClientIdsAsync(string userId, CancellationToken cancellationToken);
}
