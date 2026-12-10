namespace CompanyManagement.Application.DTOs.Auth;

public record RefreshTokenModel(string Value, DateTime ExpiresAt);
