namespace BudgetAgent.McpServer.Interfaces;

public interface ICallerContext
{
    string UserId { get; }

    Task<IReadOnlySet<int>> GetAccessibleBrandsAsync(CancellationToken ct);

    Task EnsureBrandAccessAsync(int brandId, CancellationToken ct);
}
