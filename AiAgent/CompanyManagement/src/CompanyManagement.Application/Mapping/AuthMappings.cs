using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class AuthMappings
{
    public static AuthUserResponse ToResponse(this User user, IEnumerable<string> roles)
    {
        return new AuthUserResponse(user.Id, user.DisplayName, user.Email!, roles.ToList());
    }
}
