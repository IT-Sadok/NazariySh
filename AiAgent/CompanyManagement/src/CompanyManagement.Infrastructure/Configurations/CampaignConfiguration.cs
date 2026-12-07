using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class CampaignConfiguration : IEntityTypeConfiguration<Campaign>
{
    public void Configure(EntityTypeBuilder<Campaign> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Budget).HasPrecision(18, 2);
        builder.Property(c => c.Currency).IsRequired().HasMaxLength(3);

        builder.HasOne<Client>().WithMany().HasForeignKey(c => c.ClientId).IsRequired();
        builder.HasOne<Brand>().WithMany().HasForeignKey(c => c.BrandId).IsRequired();
        builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(c => c.PoId).IsRequired();
    }
}
