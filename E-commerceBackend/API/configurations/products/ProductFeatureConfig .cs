using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.configurations.products
{
 public class ProductFeatureConfig : IEntityTypeConfiguration<ProductFeature>
    {
        public void Configure(EntityTypeBuilder<ProductFeature> builder)
        {
            builder.HasKey(pf => pf.Id);

            builder.Property(pf => pf.FeatureName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(pf => pf.FeatureValue)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasIndex(pf => new { pf.ProductId, pf.FeatureName });
        }
    }
}