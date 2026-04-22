// API/Database/Configurations/WishlistItemConfiguration.cs
using API.Entities.items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Database.Configurations
{
    public class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
    {
        public void Configure(EntityTypeBuilder<WishlistItem> builder)
        {
            builder.HasKey(w => w.Id);

            builder.Property(w => w.UserId)
                .IsRequired()
                // .HasMaxLength(450)
                ;

            builder.Property(w => w.AddedAt)
                .IsRequired();

            builder.HasOne(w => w.Product)
                .WithMany()
                .HasForeignKey(w => w.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();
        }
    }
}