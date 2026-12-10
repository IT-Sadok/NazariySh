namespace CompanyManagement.Application.Interfaces;

public interface IUserAccessService
{
    Task<IReadOnlyList<int>> GetClientIdsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetBrandIdsAsync(CancellationToken cancellationToken);
}
