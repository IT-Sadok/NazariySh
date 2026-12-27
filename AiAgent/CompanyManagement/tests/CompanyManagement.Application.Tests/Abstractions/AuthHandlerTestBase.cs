using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Auth;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Application.Tests.Abstractions;

public abstract class AuthHandlerTestBase : HandlerTestBase
{
    protected const string Password = "Valid!Pass1";
    protected const string Email = "user@company.local";
    protected const string DisplayName = "Test User";
    protected const int MaxFailedAccessAttempts = 5;

    private const int RefreshTokenLifetimeInDays = 7;

    private readonly ServiceProvider _serviceProvider;
    private readonly IServiceScope _scope;

    protected AuthHandlerTestBase()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(DbContext);
        services.AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = MaxFailedAccessAttempts;
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddRoles<Role>()
            .AddEntityFrameworkStores<CompanyDbContext>();

        _serviceProvider = services.BuildServiceProvider();
        _scope = _serviceProvider.CreateScope();

        UserManager = _scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        RoleManager = _scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
        RefreshTokenRepository = new RefreshTokenRepository(DbContext, Clock);
    }

    protected UserManager<User> UserManager { get; }

    protected RoleManager<Role> RoleManager { get; }

    protected IRefreshTokenRepository RefreshTokenRepository { get; }

    protected ICookieService Cookies { get; } = Substitute.For<ICookieService>();

    protected async Task<User> CreateUserAsync(string email = Email, string role = AuthRoles.User)
    {
        await EnsureRoleAsync(role);

        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            DisplayName = DisplayName,
            EmailConfirmed = true
        };

        (await UserManager.CreateAsync(user, Password)).Succeeded.ShouldBeTrue();
        (await UserManager.AddToRoleAsync(user, role)).Succeeded.ShouldBeTrue();

        return user;
    }

    protected async Task EnsureRoleAsync(string role)
    {
        if (!await RoleManager.RoleExistsAsync(role))
        {
            (await RoleManager.CreateAsync(new Role { Id = Guid.NewGuid(), Name = role })).Succeeded.ShouldBeTrue();
        }
    }

    protected RefreshToken CreateRefreshToken(
        Guid userId,
        string token,
        DateTime? expiresAt = null,
        DateTime? revokedAt = null)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Token = token,
            ExpiresAt = expiresAt ?? Clock.GetUtcNow().UtcDateTime.AddDays(RefreshTokenLifetimeInDays),
            RevokedAt = revokedAt
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scope.Dispose();
            _serviceProvider.Dispose();
        }

        base.Dispose(disposing);
    }
}
