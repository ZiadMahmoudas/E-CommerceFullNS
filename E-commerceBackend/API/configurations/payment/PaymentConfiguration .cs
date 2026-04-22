using API.Entities.paymentMethod;
using API.enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations
{
     public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(p => p.Method)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(PaymentStatus.Pending);

            builder.Property(p => p.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.Currency)
                .IsRequired()
                .HasMaxLength(3)
                .HasDefaultValue("USD");

            builder.Property(p => p.TransactionId)
                .HasMaxLength(200);

            builder.Property(p => p.PayerEmail)
                .HasMaxLength(100);

            builder.Property(p => p.PhoneNumber)
                .HasMaxLength(20);

            builder.Property(p => p.CardLast4)
                .HasMaxLength(4);

            builder.Property(p => p.CardBrand)
                .HasMaxLength(50);

            builder.Property(p => p.ErrorMessage)
                .HasMaxLength(500);

            // ✅ REMOVED navigation properties - keep it simple!
            
            // ✅ Indexes for performance
            builder.HasIndex(p => p.UserId);
            builder.HasIndex(p => p.OrderId);
            builder.HasIndex(p => p.TransactionId);
            builder.HasIndex(p => p.Status);
        }
    }

    public class PaymentMethodConfiguration : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> builder)
        {
            builder.HasKey(pm => pm.Id);

            builder.Property(pm => pm.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(pm => pm.DisplayName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(pm => pm.Name).IsUnique();
        }
    }

    public class UserPaymentMethodConfiguration : IEntityTypeConfiguration<UserPaymentMethod>
    {
        public void Configure(EntityTypeBuilder<UserPaymentMethod> builder)
        {
            builder.HasKey(upm => upm.Id);

            builder.Property(upm => upm.UserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.HasOne(upm => upm.PaymentMethod)
                .WithMany()
                .HasForeignKey(upm => upm.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(upm => upm.UserId);
        }
    }
}