// API/Database/DataContext.cs
using API.configurations;
using API.configurations.products;
using API.Database.Configurations;
using API.Entities;
using API.Entities.Address;
using API.Entities.Coupons;
using API.Entities.items;
using API.Entities.order;
using API.Entities.paymentMethod;
using API.Entities.persons;
using API.Entities.Products;
using API.Entities.tokens;
using Microsoft.EntityFrameworkCore;

namespace API.Database
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        // Auth & Users
        public DbSet<Persons> Person { get; set; }
        public DbSet<userProfileimages> UserProfileImages { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<PendingPasswordChange> PendingPasswordChanges { get; set; }
        public DbSet<GoogleUser> GoogleUsers { get; set; }

        // Products & Categories
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductFeature> ProductFeatures { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        // ✅ Coupons
        public DbSet<Coupon> Coupons { get; set; }
        // public DbSet<CouponProduct> CouponProducts { get; set; }
        // public DbSet<CouponCategory> CouponCategories { get; set; }
        public DbSet<CouponUsage> CouponUsages { get; set; }

        // ✅ Orders
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // ✅ Address
        public DbSet<Address> Addresses { get; set; }

        // ✅ Payments
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<UserPaymentMethod> UserPaymentMethods { get; set; }
        // public DbSet<PaymentTransaction> PaymentTransactions { get; set; } // ✅ ADDED

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply Auth configurations
            modelBuilder.ApplyConfiguration(new personsConfig());
            modelBuilder.ApplyConfiguration(new UserProfileImagesConfig());
            modelBuilder.ApplyConfiguration(new RefreshTokenConfig());
            modelBuilder.ApplyConfiguration(new PendingPasswordChangeConfig());
            modelBuilder.ApplyConfiguration(new GoogleUserConfig());

            // Apply Product configurations
            modelBuilder.ApplyConfiguration(new CategoryConfig());
            modelBuilder.ApplyConfiguration(new ProductConfig());
            modelBuilder.ApplyConfiguration(new ProductImageConfig());
            modelBuilder.ApplyConfiguration(new ProductFeatureConfig());
            modelBuilder.ApplyConfiguration(new CartItemConfiguration());
            modelBuilder.ApplyConfiguration(new WishlistItemConfiguration());

            // ✅ Coupon configurations
            modelBuilder.ApplyConfiguration(new CouponConfiguration());
            modelBuilder.ApplyConfiguration(new CouponUsageConfiguration());
            // modelBuilder.ApplyConfiguration(new CouponProductConfiguration());
            // modelBuilder.ApplyConfiguration(new CouponCategoryConfiguration());

            // ✅ Order configurations
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new OrderItemConfiguration());

            // ✅ Address configuration
            modelBuilder.ApplyConfiguration(new AddressConfiguration());

            // ✅ Payment configurations
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentMethodConfiguration());
            modelBuilder.ApplyConfiguration(new UserPaymentMethodConfiguration());
            // modelBuilder.ApplyConfiguration(new PaymentTransactionConfiguration()); // ✅ ADDED

        }
    }
}