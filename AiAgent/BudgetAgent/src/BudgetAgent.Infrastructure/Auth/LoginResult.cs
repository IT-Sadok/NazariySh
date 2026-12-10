namespace BudgetAgent.Infrastructure.Auth;

public record LoginResult(string AccessToken, DateTime ExpiresAt);
