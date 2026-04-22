// using API.Entities.paymentMethod;
// using API.enums;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Builders;

// namespace API.configurations
// {
//     public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
//     {
//         public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
//         {
//             builder.HasKey(t => t.Id);

//             builder.Property(t => t.TransactionNumber)
//                 .IsRequired()
//                 .HasMaxLength(50);

//             builder.Property(t => t.OrderId)
//                 .IsRequired();

//             builder.Property(t => t.UserId)
//                 .IsRequired();

//             builder.Property(t => t.PaymentMethodId)
//                 .IsRequired();

//             builder.Property(t => t.Amount)
//                 .IsRequired()
//                 .HasColumnType("decimal(18,2)");

//             builder.Property(t => t.Status)
//                 .IsRequired()
//                 .HasConversion<int>()
//                 .HasDefaultValue(PaymentStatus.Pending);

//             builder.Property(t => t.TransactionReference)
//                 .HasMaxLength(200);

//             builder.Property(t => t.FailureReason)
//                 .HasMaxLength(500);

//             builder.Property(t => t.CreatedAt)
//                 .IsRequired();

//             // Relationships
//             builder.HasOne(t => t.PaymentMethod)
//                 .WithMany()
//                 .HasForeignKey(t => t.PaymentMethodId)
//                 .OnDelete(DeleteBehavior.Restrict);

//             // Indexes
//             builder.HasIndex(t => t.TransactionNumber).IsUnique();
//             builder.HasIndex(t => t.OrderId);
//             builder.HasIndex(t => t.UserId);
//             builder.HasIndex(t => t.TransactionReference);
//             builder.HasIndex(t => t.Status);
//         }
//     }
// }