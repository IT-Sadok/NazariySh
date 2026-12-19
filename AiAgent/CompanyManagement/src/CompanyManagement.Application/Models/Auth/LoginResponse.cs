namespace CompanyManagement.Application.Models.Auth;

public record LoginResponse(string AccessToken, DateTime ExpiresAt, AuthUserResponse User);
