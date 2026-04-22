// API/Database/Configurations/CouponConfiguration.cs
using API.Entities.Coupons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Database.Configurations
{
   public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.Property(c => c.DiscountValue)
                .HasPrecision(18, 2);

            builder.Property(c => c.MinimumOrderAmount)
                .HasPrecision(18, 2);

            builder.Property(c => c.MaxDiscountAmount)
                .HasPrecision(18, 2);

            // ✅ Convert enums to int
            builder.Property(c => c.DiscountType)
                .HasConversion<int>();

            builder.Property(c => c.Status)
                .HasConversion<int>();

            builder.HasIndex(c => c.Code).IsUnique();
        }
    }

    public class CouponUsageConfiguration : IEntityTypeConfiguration<CouponUsage>
    {
        public void Configure(EntityTypeBuilder<CouponUsage> builder)
        {
            builder.HasKey(cu => cu.Id);

            builder.Property(cu => cu.OrderAmount)
                .HasPrecision(18, 2);

            builder.Property(cu => cu.DiscountAmount)
                .HasPrecision(18, 2);

            // ✅ One-to-Many relationship
            builder.HasOne(cu => cu.Coupon)
                .WithMany(c => c.CouponUsages)
                .HasForeignKey(cu => cu.CouponId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Index for performance
            builder.HasIndex(cu => cu.UserId);
            builder.HasIndex(cu => cu.CouponId);
        }
    }

    // public class CouponProductConfiguration : IEntityTypeConfiguration<CouponProduct>
    // {
    //     public void Configure(EntityTypeBuilder<CouponProduct> builder)
    //     {
    //         builder.HasKey(cp => cp.Id);

    //         builder.HasOne(cp => cp.Coupon)
    //             .WithMany(c => c.CouponProducts)
    //             .HasForeignKey(cp => cp.CouponId)
    //             .OnDelete(DeleteBehavior.Cascade);

    //         builder.HasOne(cp => cp.Product)
    //             .WithMany()
    //             .HasForeignKey(cp => cp.ProductId)
    //             .OnDelete(DeleteBehavior.Restrict);

    //         builder.HasIndex(cp => new { cp.CouponId, cp.ProductId }).IsUnique();
    //     }
    // }

    // public class CouponCategoryConfiguration : IEntityTypeConfiguration<CouponCategory>
    // {
    //     public void Configure(EntityTypeBuilder<CouponCategory> builder)
    //     {
    //         builder.HasKey(cc => cc.Id);

    //         builder.HasOne(cc => cc.Coupon)
    //             .WithMany(c => c.CouponCategories)
    //             .HasForeignKey(cc => cc.CouponId)
    //             .OnDelete(DeleteBehavior.Cascade);

    //         builder.HasOne(cc => cc.Category)
    //             .WithMany()
    //             .HasForeignKey(cc => cc.CategoryId)
    //             .OnDelete(DeleteBehavior.Restrict);

    //         builder.HasIndex(cc => new { cc.CouponId, cc.CategoryId }).IsUnique();
    //     }
    // }
}