using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Configurations;

internal sealed class UserClientConfiguration : IEntityTypeConfiguration<UserClient>
{
    public void Configure(EntityTypeBuilder<UserClient> builder)
    {
        builder.HasKey(u => new { u.UserId, u.ClientId });
        builder.Property(u => u.UserId).HasMaxLength(100);

        builder.HasOne<Client>().WithMany().HasForeignKey(u => u.ClientId).IsRequired();
    }
}
