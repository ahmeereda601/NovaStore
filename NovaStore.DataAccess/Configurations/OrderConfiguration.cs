using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NovaStore.DataAccess.Models;

namespace NovaStore.DataAccess.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(order => order.Id);

        builder.Property(order => order.Id)
            .HasMaxLength(40);

        builder.Property(order => order.Subtotal)
            .HasPrecision(18, 2);

        builder.Property(order => order.Shipping)
            .HasPrecision(18, 2);

        builder.Property(order => order.Status)
            .HasMaxLength(30)
            .IsRequired();

        builder.Ignore(order => order.Total);

        builder.OwnsOne(order => order.Customer, customer =>
        {
            customer.Property(input => input.FullName).HasMaxLength(80);
            customer.Property(input => input.Email).HasMaxLength(150);
            customer.Property(input => input.Phone).HasMaxLength(30);
            customer.Property(input => input.Address).HasMaxLength(300);
            customer.Property(input => input.City).HasMaxLength(80);
            customer.Property(input => input.Notes).HasMaxLength(1000);
            customer.Property(input => input.PaymentMethod).HasMaxLength(30);
            customer.Property(input => input.WalletProvider).HasMaxLength(30);
            customer.Ignore(input => input.CardholderName);
            customer.Ignore(input => input.CardNumber);
            customer.Ignore(input => input.ExpiryMonth);
            customer.Ignore(input => input.ExpiryYear);
            customer.Ignore(input => input.CVV);
            customer.Ignore(input => input.WalletPhone);
        });

        builder.HasMany(order => order.Items)
            .WithOne(item => item.Order)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
