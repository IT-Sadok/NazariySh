using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
{
    public void Configure(EntityTypeBuilder<Proposal> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.IdempotencyKey).IsRequired().HasMaxLength(200);
        builder.Property(p => p.DraftId).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.Currency).IsRequired().HasMaxLength(3);
        builder.Property(p => p.Rationale).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.RunId).IsRequired().HasMaxLength(32);
        builder.Property(p => p.RequestedBy).IsRequired().HasMaxLength(100);
        builder.Property(p => p.PolicyReason).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.PolicyVersion).IsRequired().HasMaxLength(50);
        builder.Property(p => p.FailureReason).HasMaxLength(2000);

        // Maps to the PostgreSQL xmin column, so two requests changing the same proposal cannot both win.
        builder.Property<uint>("Version").IsRowVersion();

        builder.HasIndex(p => p.IdempotencyKey).IsUnique().HasFilter(ActiveStatusFilter());
        builder.HasIndex(p => new { p.BrandId, p.Status, p.CreatedAt });
        builder.HasIndex(p => new { p.Status, p.ExpiresAt });
        builder.HasIndex(p => new { p.BrandId, p.ActionType });

        builder.HasOne(p => p.Evaluation)
            .WithOne()
            .HasForeignKey<ProposalEvaluation>(e => e.ProposalId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Confidence)
            .WithOne()
            .HasForeignKey<ProposalConfidence>(c => c.ProposalId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Snapshot)
            .WithOne()
            .HasForeignKey<ProposalSnapshot>(s => s.ProposalId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.History)
            .WithOne()
            .HasForeignKey(h => h.ProposalId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static string ActiveStatusFilter()
    {
        var active = Enum.GetValues<ProposalStatus>()
            .Where(ProposalLifecycle.IsActive)
            .Select(s => $"'{s}'");

        return $"\"{nameof(Proposal.Status)}\" IN ({string.Join(", ", active)})";
    }
}
