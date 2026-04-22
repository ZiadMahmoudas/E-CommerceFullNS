using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.products
{
    public class ProductFeatureDto
    {
        public int Id { get; set; }
        public string FeatureName { get; set; } = string.Empty;
        public string FeatureValue { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}