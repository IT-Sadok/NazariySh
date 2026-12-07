using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Currency).IsRequired().HasMaxLength(3);

        builder.HasOne<Client>().WithMany().HasForeignKey(p => p.ClientId).IsRequired();
        builder.HasOne<Brand>().WithMany().HasForeignKey(p => p.BrandId).IsRequired();
        builder.HasMany(p => p.Lines).WithOne().HasForeignKey(l => l.PoId).IsRequired();
    }
}
