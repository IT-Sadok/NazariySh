using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalSnapshotSupplierConfiguration : IEntityTypeConfiguration<ProposalSnapshotSupplier>
{
    public void Configure(EntityTypeBuilder<ProposalSnapshotSupplier> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SupplierName).IsRequired().HasMaxLength(200);
    }
}
