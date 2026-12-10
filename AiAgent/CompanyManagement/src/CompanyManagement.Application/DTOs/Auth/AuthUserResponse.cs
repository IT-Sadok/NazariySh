namespace CompanyManagement.Application.DTOs.Auth;

public record AuthUserResponse(Guid Id, string Name, string Email, IReadOnlyList<string> Roles);
