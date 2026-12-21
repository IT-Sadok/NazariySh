namespace CompanyManagement.Application.Models.Auth;

public record AccessTokenModel(string Value, DateTime ExpiresAt);
