namespace CompanyManagement.Application.DTOs.Auth;

public record AccessToken(string Value, DateTime ExpiresAt);
