using BudgetAgent.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BudgetAgent.Infrastructure.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Message).IsRequired().HasMaxLength(2000);
        builder.Property(n => n.RunId).HasMaxLength(32);

        builder.HasIndex(n => new { n.BrandId, n.CreatedAt });

        builder.HasOne<Proposal>()
            .WithMany()
            .HasForeignKey(n => n.ProposalId)
            .IsRequired(false);
    }
}
