using CompanyManagement.Common.Mediator;
using CompanyManagement.Application.Extensions;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Features.Auth.Commands.Register;

internal sealed class RegisterCommandHandler(UserManager<User> userManager, IUnitOfWork unitOfWork)
    : ICommandHandler<RegisterCommand, AuthUserResponse>
{
    public async Task<AuthUserResponse> HandleAsync(RegisterCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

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

        var createResult = await userManager.CreateAsync(user, request.Password);
        createResult.EnsureSucceeded("Failed to create user");

        var addToRoleResult = await userManager.AddToRoleAsync(user, AuthRoles.User);
        addToRoleResult.EnsureSucceeded($"Failed to add role '{AuthRoles.User}'");

        await transaction.CommitAsync(cancellationToken);

        return user.ToResponse([AuthRoles.User]);
    }
}
