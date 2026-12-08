using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Tools;

namespace BudgetAgent.McpServer.Services;

public class CallerContext(IHttpContextAccessor httpContextAccessor, ICompanyApiClient companyApi) : ICallerContext
{
    public const string UserHeader = "X-User-Id";

    private IReadOnlySet<int>? _brands;

    public string UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.Request.Headers[UserHeader].ToString();
            return string.IsNullOrWhiteSpace(value) ? throw ToolErrors.Unauthenticated() : value;
        }
    }

    public async Task<IReadOnlySet<int>> GetAccessibleBrandsAsync(CancellationToken ct) =>
        _brands ??= await companyApi.GetUserBrandsAsync(UserId, ct);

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
