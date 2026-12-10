using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Amount).HasPrecision(18, 2);
        builder.Property(i => i.Currency).IsRequired().HasMaxLength(3);
        builder.HasIndex(i => new { i.BrandId, i.Date });

        builder.HasOne<Brand>().WithMany().HasForeignKey(i => i.BrandId).IsRequired();
        builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(i => i.PoId).IsRequired();
        builder.HasOne<Supplier>().WithMany().HasForeignKey(i => i.SupplierId).IsRequired();
    }
}
