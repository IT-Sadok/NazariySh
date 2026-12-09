using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Time;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Seeding;

internal sealed class DatabaseSeeder(CompanyDbContext db, ITimeProvider clock) : IDatabaseSeeder
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (await db.Clients.AnyAsync(cancellationToken))
        {
            return;
        }

        await SeedAsync(cancellationToken);
    }

    public async Task ResetAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);
        await TruncateAllTablesAsync(cancellationToken);
        await SeedAsync(cancellationToken);
    }

    private async Task TruncateAllTablesAsync(CancellationToken cancellationToken)
    {
        var tables = string.Join(", ", db.Model.GetEntityTypes().Select(e => $"\"{e.GetTableName()}\""));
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
        db.UserClients.AddRange(data.UserClients);

        await db.SaveChangesAsync(cancellationToken);
        db.ChangeTracker.Clear();

        await SyncIdentitySequencesAsync(cancellationToken);
    }

    // Rows seeded with explicit ids do not advance Postgres identity sequences, so the next generated id would collide.
    private async Task SyncIdentitySequencesAsync(CancellationToken cancellationToken)
    {
        foreach (var entityType in db.Model.GetEntityTypes())
        {
            var key = entityType.FindPrimaryKey();
            if (key is null || key.Properties.Count != 1 || key.Properties[0].ClrType != typeof(int))
            {
                continue;
            }

            var table = entityType.GetTableName();
            var column = key.Properties[0].GetColumnName();
            var sql = $"SELECT setval(pg_get_serial_sequence('\"{table}\"', '{column}'), MAX(\"{column}\")) FROM \"{table}\"";

            await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
        }
    }
}
