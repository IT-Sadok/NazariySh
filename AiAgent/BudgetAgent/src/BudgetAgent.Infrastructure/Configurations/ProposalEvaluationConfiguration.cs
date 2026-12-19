using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalEvaluationConfiguration : IEntityTypeConfiguration<ProposalEvaluation>
{
    public void Configure(EntityTypeBuilder<ProposalEvaluation> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.SpendLimit).HasPrecision(18, 2);

        builder.HasIndex(e => e.ProposalId).IsUnique();
    }
}
