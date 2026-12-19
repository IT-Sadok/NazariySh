using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Interfaces;

public interface ITokenProvider
{
    AccessToken GenerateAccessToken(User user, IEnumerable<string> roles);

    RefreshTokenModel GenerateRefreshToken();
}
