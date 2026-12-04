using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Configurations;

public sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(user => user.FullName)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(user => user.StoreAccountId)
            .IsRequired(false);

        builder.HasIndex(user => user.StoreAccountId)
            .IsUnique()
            .HasFilter("[StoreAccountId] IS NOT NULL");

        builder.HasIndex(user => user.NormalizedEmail)
            .IsUnique()
            .HasFilter("[NormalizedEmail] IS NOT NULL");
    }
}
