namespace CompanyManagement.Application.Models.Auth;

public record AuthUserResponse(Guid Id, string Name, string Email, IReadOnlyList<string> Roles);
