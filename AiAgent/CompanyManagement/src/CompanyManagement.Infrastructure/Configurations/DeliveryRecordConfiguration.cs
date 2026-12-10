using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class DeliveryRecordConfiguration : IEntityTypeConfiguration<DeliveryRecord>
{
    public void Configure(EntityTypeBuilder<DeliveryRecord> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Cost).HasPrecision(18, 2);
        builder.Property(d => d.Currency).IsRequired().HasMaxLength(3);
        builder.HasIndex(d => new { d.BrandId, d.Date });

        builder.HasOne<Brand>().WithMany().HasForeignKey(d => d.BrandId).IsRequired();
        builder.HasOne<Campaign>().WithMany().HasForeignKey(d => d.CampaignId).IsRequired();
        builder.HasOne<Supplier>().WithMany().HasForeignKey(d => d.SupplierId).IsRequired();
        builder.HasOne<Placement>().WithMany().HasForeignKey(d => d.PlacementId).IsRequired();
    }
}
