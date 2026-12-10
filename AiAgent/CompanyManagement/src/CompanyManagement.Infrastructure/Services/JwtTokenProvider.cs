using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CompanyManagement.Application.DTOs.Auth;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CompanyManagement.Infrastructure.Services;

public class JwtTokenProvider(IOptions<JwtOptions> options, ITimeProvider timeProvider) : ITokenProvider
{
    private const int RefreshTokenBytes = 64;

    private const string Algorithm = SecurityAlgorithms.HmacSha256;

    private readonly JwtOptions _jwt = options.Value;

    public AccessToken GenerateAccessToken(User user, IEnumerable<string> roles)
    {
        ArgumentException.ThrowIfNullOrEmpty(user.DisplayName);
        ArgumentException.ThrowIfNullOrEmpty(user.Email);

        var claims = GetTokenClaims(user, roles);

        var expiresAt = timeProvider.UtcNow.UtcDateTime.AddMinutes(_jwt.AccessTokenExpiryInMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            SigningCredentials = new SigningCredentials(key, Algorithm)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);

        return new AccessToken(token, expiresAt);
    }

    public RefreshTokenModel GenerateRefreshToken()
    {
        var value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(RefreshTokenBytes));
        var expiresAt = timeProvider.UtcNow.UtcDateTime.AddDays(_jwt.RefreshTokenExpiryInDays);

        return new RefreshTokenModel(value, expiresAt);
    }

    private static List<Claim> GetTokenClaims(User user, IEnumerable<string> roles)
    {
        ArgumentException.ThrowIfNullOrEmpty(user.DisplayName);
        ArgumentException.ThrowIfNullOrEmpty(user.Email);

        var tokenClaims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.DisplayName),
            new(ClaimTypes.Email, user.Email)
        };

        tokenClaims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        return tokenClaims;
    }
}
