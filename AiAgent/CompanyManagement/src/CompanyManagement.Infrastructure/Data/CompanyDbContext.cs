using CompanyManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Data;

public class CompanyDbContext : IdentityDbContext<User, Role, Guid>
{
    public CompanyDbContext()
    {
    }

    public CompanyDbContext(DbContextOptions<CompanyDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; }

    public DbSet<Brand> Brands { get; set; }

    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    public DbSet<PoLine> PoLines { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    public DbSet<Placement> Placements { get; set; }

    public DbSet<Campaign> Campaigns { get; set; }

    public DbSet<DeliveryRecord> Deliveries { get; set; }

    public DbSet<Invoice> Invoices { get; set; }

    public DbSet<ExecutedOrder> ExecutedOrders { get; set; }

    public DbSet<UserClient> UserClients { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(CompanyDbContext).Assembly);
    }
}
