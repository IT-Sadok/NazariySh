using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalTransitionHistoryConfiguration : IEntityTypeConfiguration<ProposalTransitionHistory>
{
    public void Configure(EntityTypeBuilder<ProposalTransitionHistory> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Actor).IsRequired().HasMaxLength(100);
        builder.Property(h => h.Reason).IsRequired().HasMaxLength(2000);
        builder.Property(h => h.PolicyVersion).IsRequired().HasMaxLength(50);

        builder.HasIndex(h => new { h.ProposalId, h.To });
    }
}
