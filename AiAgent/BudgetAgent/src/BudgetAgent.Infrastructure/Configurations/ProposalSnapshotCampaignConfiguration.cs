using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalSnapshotCampaignConfiguration : IEntityTypeConfiguration<ProposalSnapshotCampaign>
{
    public void Configure(EntityTypeBuilder<ProposalSnapshotCampaign> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
    }
}
