namespace BudgetAgent.Application.Common;

public interface IAccessTokenProvider
{
    string GetCallerToken();

    Task<string> GetTokenAsync(string userId, CancellationToken cancellationToken);
}
