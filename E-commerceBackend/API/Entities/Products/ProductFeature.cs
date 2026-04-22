using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.Products
{
    public class ProductFeature
    {
            public int Id { get; set; }
        public int ProductId { get; set; }
        public string FeatureName { get; set; } = string.Empty; // e.g., "Screen Size", "RAM"
        public string FeatureValue { get; set; } = string.Empty; // e.g., "6.7 inch", "8GB"
        public int DisplayOrder { get; set; } = 0;

        // Navigation Property
        public virtual Product Product { get; set; } = null!;
    }
}