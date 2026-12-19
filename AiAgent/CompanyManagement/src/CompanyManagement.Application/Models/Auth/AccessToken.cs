namespace CompanyManagement.Application.Models.Auth;

public record AccessToken(string Value, DateTime ExpiresAt);
