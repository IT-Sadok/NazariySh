namespace BudgetAgent.McpServer.Interfaces;

public interface IUserContext
{
    Guid UserId { get; }

    Task<IReadOnlySet<int>> GetAccessibleBrandsAsync(CancellationToken ct);

    Task EnsureBrandAccessAsync(int brandId, CancellationToken ct);
}
