namespace BudgetAgent.Application.Common;

public interface IAccessTokenProvider
{
    string GetCallerToken();
}
