namespace BudgetAgent.Application.Common;

public interface ISystemTokenProvider
{
    Task<string> GetTokenAsync(CancellationToken cancellationToken);
}
