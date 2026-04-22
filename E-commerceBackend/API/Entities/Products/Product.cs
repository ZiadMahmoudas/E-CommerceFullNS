using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.Products
{
    public class Product
    {
                public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; } // للخصومات
        public int DiscountPercentage { get; set; } = 0;
        public int Stock { get; set; } = 0;
        public string ImageUrl { get; set; } = string.Empty;
        public string CloudinaryPublicId { get; set; } = string.Empty;
        public double Rating { get; set; } = 0.0;
        public int ReviewsCount { get; set; } = 0;
        public bool IsFeatured { get; set; } = false; // للمنتجات المميزة
        public bool IsBestSeller { get; set; } = false;
        public bool IsFlashSale { get; set; } = false;
        public bool IsNewArrival { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Foreign Key
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        // Navigation Properties
        public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
        public virtual ICollection<ProductFeature> ProductFeatures { get; set; } = new List<ProductFeature>();

    }
}