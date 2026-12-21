using CompanyManagement.Application.Interfaces;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Seeding;

internal sealed class DatabaseSeeder(
    CompanyDbContext db,
    UserManager<User> userManager,
    RoleManager<Role> roleManager) : IDatabaseSeeder
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (!await db.Users.AnyAsync(cancellationToken))
        {
            await SeedIdentityAsync();
        }
    }

    private async Task SeedIdentityAsync()
    {
        foreach (var role in SeedUsers.Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSucceeded(await roleManager.CreateAsync(new Role { Id = Guid.NewGuid(), Name = role }));
            }
        }

        foreach (var seed in SeedUsers.All)
        {
            var user = new User
            {
                Id = seed.Id,
                UserName = seed.Email,
                DisplayName = seed.Name,
                Email = seed.Email,
                EmailConfirmed = true
            };

            EnsureSucceeded(await userManager.CreateAsync(user, seed.Password));
            EnsureSucceeded(await userManager.AddToRoleAsync(user, seed.Role));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Identity seeding failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
