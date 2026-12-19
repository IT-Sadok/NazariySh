using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class ExecutedOrderConfiguration : IEntityTypeConfiguration<ExecutedOrder>
{
    public void Configure(EntityTypeBuilder<ExecutedOrder> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Kind).HasConversion<string>().HasMaxLength(50);
        builder.Property(o => o.Amount).HasPrecision(18, 2);
        builder.Property(o => o.Currency).IsRequired().HasMaxLength(3);
        builder.Property(o => o.IdempotencyKey).IsRequired().HasMaxLength(200);

        builder.HasIndex(o => o.IdempotencyKey).IsUnique();
    }
}
