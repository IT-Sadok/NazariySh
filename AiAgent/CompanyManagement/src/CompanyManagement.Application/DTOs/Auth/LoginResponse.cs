namespace CompanyManagement.Application.DTOs.Auth;

public record LoginResponse(string AccessToken, DateTime ExpiresAt, AuthUserResponse User);
