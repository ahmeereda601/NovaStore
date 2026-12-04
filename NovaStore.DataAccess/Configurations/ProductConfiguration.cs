using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(product => product.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(product => product.Category)
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(product => product.Description)
            .HasMaxLength(4000);

        builder.Property(product => product.Price)
            .HasPrecision(18, 2);

        builder.Property(product => product.OldPrice)
            .HasPrecision(18, 2);

        builder.Property(product => product.Image)
            .HasMaxLength(2048);

        builder.Property(product => product.Badge)
            .HasMaxLength(80);

        builder.Ignore(product => product.Rating);
    }
}
