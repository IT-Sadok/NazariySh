using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class PoLineConfiguration : IEntityTypeConfiguration<PoLine>
{
    public void Configure(EntityTypeBuilder<PoLine> builder)
    {
        builder.HasKey(l => l.LineId);
        builder.Property(l => l.Description).IsRequired().HasMaxLength(200);
        builder.Property(l => l.Amount).HasPrecision(18, 2);
        builder.Property(l => l.Currency).IsRequired().HasMaxLength(3);
    }
}
