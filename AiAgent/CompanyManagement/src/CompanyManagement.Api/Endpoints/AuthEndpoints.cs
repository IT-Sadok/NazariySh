using CompanyManagement.Common.Mediator;
using CompanyManagement.Application.Features.Auth.Commands.Login;
using CompanyManagement.Application.Features.Auth.Commands.Logout;
using CompanyManagement.Application.Features.Auth.Commands.RefreshToken;
using CompanyManagement.Application.Features.Auth.Commands.Register;
using CompanyManagement.Application.Features.Auth.Queries.GetCurrentUser;
using CompanyManagement.Application.Models.Auth;

namespace CompanyManagement.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("auth")
            .WithTags("Auth");

        group.MapPost("register", async (RegisterRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var user = await sender.SendAsync<RegisterCommand, AuthUserResponse>(new RegisterCommand(request), cancellationToken);
            return TypedResults.Created("/api/auth/me", user);
        }).AllowAnonymous();

        group.MapPost("login", async (LoginRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var login = await sender.SendAsync<LoginCommand, LoginResponse>(new LoginCommand(request), cancellationToken);
            return TypedResults.Ok(login);
        }).AllowAnonymous();

        group.MapPost("refresh", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var login = await sender.SendAsync<RefreshTokenCommand, LoginResponse>(new RefreshTokenCommand(), cancellationToken);
            return TypedResults.Ok(login);
        }).AllowAnonymous();

        group.MapPost("logout", async (ISender sender, CancellationToken cancellationToken) =>
        {
            await sender.SendAsync(new LogoutCommand(), cancellationToken);
            return TypedResults.NoContent();
        });

        group.MapGet("me", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var user = await sender.QueryAsync<GetCurrentUserQuery, AuthUserResponse>(new GetCurrentUserQuery(), cancellationToken);
            return TypedResults.Ok(user);
        });
    }
}
