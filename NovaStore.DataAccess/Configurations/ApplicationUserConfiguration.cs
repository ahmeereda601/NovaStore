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

        builder.Property(user => user.Address)
            .HasMaxLength(300);

        builder.Property(user => user.City)
            .HasMaxLength(80);

        builder.Property(user => user.LegacyCustomerId)
            .IsRequired(false);

        builder.HasIndex(user => user.LegacyCustomerId)
            .IsUnique()
            .HasFilter("[LegacyCustomerId] IS NOT NULL");

        builder.Property(user => user.FavoriteProductIdsData)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

    }
}
