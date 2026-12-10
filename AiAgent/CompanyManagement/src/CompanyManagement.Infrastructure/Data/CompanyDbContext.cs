using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Data;

public class CompanyDbContext : DbContext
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyDbContext).Assembly);
    }
}
