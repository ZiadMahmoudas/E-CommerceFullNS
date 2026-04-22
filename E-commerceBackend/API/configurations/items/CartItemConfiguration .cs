// API/Database/Configurations/CartItemConfiguration.cs
using API.Entities.items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Database.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.UserId)
                .IsRequired()
                // .HasMaxLength(450)
                ;

            builder.Property(c => c.Quantity)
                .IsRequired();

            builder.Property(c => c.PriceAtAdd)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(c => c.AddedAt)
                .IsRequired();

            builder.HasOne(c => c.Product)
                .WithMany()
                .HasForeignKey(c => c.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => new { c.UserId, c.ProductId })
                .IsUnique();
        }
    }
}