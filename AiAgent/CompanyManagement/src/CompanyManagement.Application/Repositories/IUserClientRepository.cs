namespace CompanyManagement.Application.Repositories;

public interface IUserClientRepository
{
    Task<IReadOnlyList<int>> GetClientIdsAsync(Guid userId, CancellationToken cancellationToken);
}
