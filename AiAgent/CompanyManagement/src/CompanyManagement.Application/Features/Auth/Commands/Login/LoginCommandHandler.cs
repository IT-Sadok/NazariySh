using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Features.Auth.Commands.Login;

internal sealed class LoginCommandHandler(UserManager<User> userManager, IAuthTokenService authTokenService)
    : ICommandHandler<LoginCommand, LoginResponse>
{
    private const string InvalidCredentialsMessage = "Invalid credentials.";

    public async Task<LoginResponse> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var user = await userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedException(InvalidCredentialsMessage);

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

        return await authTokenService.IssueAsync(user, replacedToken: null, cancellationToken);
    }
}
