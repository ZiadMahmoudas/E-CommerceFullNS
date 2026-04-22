using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.products
{
    public class CreateProductFeatureDto
    {
         [Required]
        [MaxLength(100)]
        public string FeatureName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FeatureValue { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 0;
    }
}