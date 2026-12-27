namespace CompanyManagement.Application.Models.Auth;

public record RefreshTokenModel(string Value, DateTime ExpiresAt);
