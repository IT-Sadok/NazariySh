using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Tools;
using CompanyManagement.Common.Auth;

namespace BudgetAgent.McpServer.Services;

public class UserContext(IHttpContextAccessor httpContextAccessor, ICompanyApiClient companyApi) : IUserContext
{
    private IReadOnlySet<int>? _brands;

    public Guid UserId =>
        httpContextAccessor.HttpContext?.User.GetUserIdOrDefault() ?? throw ToolErrors.Unauthenticated();

    public async Task<IReadOnlySet<int>> GetAccessibleBrandsAsync(CancellationToken ct) =>
        _brands ??= await companyApi.GetUserBrandsAsync(ct);

    public async Task EnsureBrandAccessAsync(int brandId, CancellationToken ct)
    {
        if (brandId <= 0)
        {
            throw ToolErrors.Invalid("brandId must be a positive number.");
        }

        var brands = await GetAccessibleBrandsAsync(ct);
        if (!brands.Contains(brandId))
        {
            throw ToolErrors.Forbidden($"Caller has no access to brand '{brandId}' (or it does not exist).");
        }
    }
}
