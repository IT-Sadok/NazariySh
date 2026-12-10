using CompanyManagement.Application.DTOs.Auth;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Services;

public class AuthService(
    UserManager<User> userManager,
    ITokenProvider tokenProvider,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    ICookieService cookieService,
    IUserContext userContext,
    ITimeProvider timeProvider,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator) : IAuthService
{
    public const string RefreshTokenCookieName = "refreshToken";

    private const string InvalidCredentialsMessage = "Invalid credentials.";

    public async Task<AuthUserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        await registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        if (await userManager.FindByEmailAsync(request.Email) is not null)
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new User
        {
            UserName = request.Email,
            DisplayName = request.Name,
            Email = request.Email,
            EmailConfirmed = true
        };

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var created = await userManager.CreateAsync(user, request.Password);
        EnsureSucceeded(created, "Failed to create user");

        var roleAdded = await userManager.AddToRoleAsync(user, AuthRoles.User);
        EnsureSucceeded(roleAdded, $"Failed to add role '{AuthRoles.User}'");

        await transaction.CommitAsync(cancellationToken);

        return user.ToResponse([AuthRoles.User]);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        var isLockedOut = await userManager.IsLockedOutAsync(user);
        var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);

        if (!isPasswordValid && !isLockedOut)
        {
            await userManager.AccessFailedAsync(user);
        }

        if (isLockedOut || !isPasswordValid)
        {
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        await userManager.ResetAccessFailedCountAsync(user);

        return await IssueTokensAsync(user, null, cancellationToken);
    }

    public async Task<LoginResponse> RefreshAsync(CancellationToken cancellationToken)
    {
        var incoming = cookieService.GetCookie(RefreshTokenCookieName);

        if (string.IsNullOrEmpty(incoming))
        {
            throw new UnauthorizedException("Refresh token is required.");
        }

        var stored = await refreshTokenRepository.FindByTokenAsync(incoming, cancellationToken)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (stored.IsRevoked)
        {
            await refreshTokenRepository.RevokeAllForUserAsync(stored.UserId, cancellationToken);
            cookieService.RemoveCookie(RefreshTokenCookieName);

            throw new UnauthorizedException("Refresh token re-use detected. All sessions revoked.");
        }

        if (timeProvider.UtcNow.UtcDateTime >= stored.ExpiresAt)
        {
            cookieService.RemoveCookie(RefreshTokenCookieName);
            throw new UnauthorizedException("Refresh token expired.");
        }

        var user = await userManager.FindByIdAsync(stored.UserId.ToString())
            ?? throw new UnauthorizedException("User not found.");

        if (await userManager.IsLockedOutAsync(user))
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        stored.RevokedAt = timeProvider.UtcNow.UtcDateTime;

        return await IssueTokensAsync(user, stored, cancellationToken);
    }

    public async Task LogoutAsync(CancellationToken cancellationToken)
    {
        await refreshTokenRepository.RevokeAllForUserAsync(userContext.UserId, cancellationToken);
        cookieService.RemoveCookie(RefreshTokenCookieName);
    }

    public async Task<AuthUserResponse> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userContext.UserId.ToString())
            ?? throw new NotFoundException("User not found.");

        var roles = await userManager.GetRolesAsync(user);

        return user.ToResponse(roles);
    }

    private async Task<LoginResponse> IssueTokensAsync(User user, RefreshToken? replaced, CancellationToken cancellationToken)
    {
        var roles = await userManager.GetRolesAsync(user);
        var accessToken = tokenProvider.GenerateAccessToken(user, roles);
        var refreshToken = tokenProvider.GenerateRefreshToken();

        if (replaced is not null)
        {
            replaced.ReplacedByToken = refreshToken.Value;
        }

        refreshTokenRepository.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken.Value,
            ExpiresAt = refreshToken.ExpiresAt
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);

        cookieService.SetCookie(RefreshTokenCookieName, refreshToken.Value, refreshToken.ExpiresAt);

        return new LoginResponse(accessToken.Value, accessToken.ExpiresAt, user.ToResponse(roles));
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (result.Succeeded)
        {
            return;
        }

        var details = string.Join(", ", result.Errors.Select(e => e.Description));
        throw new InvalidOperationException($"{message}: {details}");
    }
}
