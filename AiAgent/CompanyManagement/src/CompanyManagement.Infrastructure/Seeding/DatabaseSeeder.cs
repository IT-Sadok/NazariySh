using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace CompanyManagement.Infrastructure.Seeding;

internal sealed class DatabaseSeeder(
    CompanyDbContext db,
    ITimeProvider clock,
    UserManager<User> userManager,
    RoleManager<Role> roleManager) : IDatabaseSeeder
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (!await db.Clients.AnyAsync(cancellationToken))
        {
            await SeedAsync(cancellationToken);
            return;
        }

        if (!await db.Users.AnyAsync(cancellationToken))
        {
            await SeedIdentityAsync(cancellationToken);
        }
    }

    public async Task ResetAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);
        await TruncateAllTablesAsync(cancellationToken);
        await SeedAsync(cancellationToken);
    }

    private async Task TruncateAllTablesAsync(CancellationToken cancellationToken)
    {
        var sqlHelper = db.GetService<ISqlGenerationHelper>();
        var tables = string.Join(", ", db.Model.GetEntityTypes().Select(e => sqlHelper.DelimitIdentifier(e.GetTableName()!)));
        var sql = "TRUNCATE TABLE " + tables + " RESTART IDENTITY CASCADE";

        await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        var data = SeedData.Create(clock.UtcNow);

        db.Clients.AddRange(data.Clients);
        db.Brands.AddRange(data.Brands);
        db.Suppliers.AddRange(data.Suppliers);
        db.Placements.AddRange(data.Placements);
        db.PurchaseOrders.AddRange(data.PurchaseOrders);
        db.Campaigns.AddRange(data.Campaigns);
        db.Deliveries.AddRange(data.Deliveries);
        db.Invoices.AddRange(data.Invoices);

        await db.SaveChangesAsync(cancellationToken);
        db.ChangeTracker.Clear();

        await SyncIdentitySequencesAsync(cancellationToken);
        await SeedIdentityAsync(cancellationToken);
    }

    private async Task SeedIdentityAsync(CancellationToken cancellationToken)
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

            db.UserClients.AddRange(seed.ClientIds.Select(clientId => new UserClient { UserId = seed.Id, ClientId = clientId }));
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Identity seeding failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private async Task SyncIdentitySequencesAsync(CancellationToken cancellationToken)
    {
        var sqlHelper = db.GetService<ISqlGenerationHelper>();

        foreach (var entityType in db.Model.GetEntityTypes())
        {
            var key = entityType.FindPrimaryKey();
            if (key is null || key.Properties.Count != 1 || key.Properties[0].ClrType != typeof(int))
            {
                continue;
            }

            var table = sqlHelper.DelimitIdentifier(entityType.GetTableName()!);
            var column = key.Properties[0].GetColumnName();

            var sql = $"SELECT setval(pg_get_serial_sequence({{0}}, {{1}}), MAX({sqlHelper.DelimitIdentifier(column)})) FROM {table}";

            await db.Database.ExecuteSqlRawAsync(sql, [table, column], cancellationToken);
        }
    }
}
