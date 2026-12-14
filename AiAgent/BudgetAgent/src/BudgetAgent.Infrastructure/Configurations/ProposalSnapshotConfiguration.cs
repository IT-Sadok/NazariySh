using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalSnapshotConfiguration : IEntityTypeConfiguration<ProposalSnapshot>
{
    public void Configure(EntityTypeBuilder<ProposalSnapshot> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.BrandName).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Currency).IsRequired().HasMaxLength(3);
        builder.PrimitiveCollection(s => s.DataQualityFlags).ElementType().HasConversion<string>().HasMaxLength(30);

        builder.HasIndex(s => s.ProposalId).IsUnique();

        builder.HasMany(s => s.Suppliers)
            .WithOne()
            .HasForeignKey(s => s.ProposalSnapshotId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Campaigns)
            .WithOne()
            .HasForeignKey(c => c.ProposalSnapshotId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
