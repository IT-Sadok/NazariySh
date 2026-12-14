using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalConfidenceConfiguration : IEntityTypeConfiguration<ProposalConfidence>
{
    public void Configure(EntityTypeBuilder<ProposalConfidence> builder)
    {
        builder.HasKey(c => c.Id);

        builder.HasIndex(c => c.ProposalId).IsUnique();
    }
}
