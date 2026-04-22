using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations.products
{
     public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                // .HasMaxLength(200)
                ;

            builder.Property(p => p.Description)
                // .HasMaxLength(2000)
                ;

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.OldPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.ImageUrl)
                // .HasMaxLength(500)
                ;

            builder.Property(p => p.CloudinaryPublicId)
                // .HasMaxLength(200)
                ;

            builder.Property(p => p.Rating)
                .HasColumnType("decimal(3,2)")
                .HasDefaultValue(0.0);

            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(p => p.Name);
            builder.HasIndex(p => p.CategoryId);
            builder.HasIndex(p => p.IsBestSeller);
            builder.HasIndex(p => p.IsFlashSale);
            builder.HasIndex(p => p.IsFeatured);

            builder.HasMany(p => p.ProductImages)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.ProductFeatures)
                .WithOne(pf => pf.Product)
                .HasForeignKey(pf => pf.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
        
}