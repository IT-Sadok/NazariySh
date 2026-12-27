using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Interfaces;

public interface ITokenProvider
{
    AccessTokenModel GenerateAccessToken(User user, IEnumerable<string> roles);

    RefreshTokenModel GenerateRefreshToken();
}
