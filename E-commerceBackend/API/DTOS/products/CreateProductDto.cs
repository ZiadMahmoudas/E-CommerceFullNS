using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.products
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Old price must be greater than 0")]
        public decimal? OldPrice { get; set; }

        [Range(0, 100)]
        public int DiscountPercentage { get; set; } = 0;

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        public bool IsFeatured { get; set; } = false;
        public bool IsBestSeller { get; set; } = false;
        public bool IsFlashSale { get; set; } = false;
        public bool IsNewArrival { get; set; } = false;

        public List<CreateProductFeatureDto> Features { get; set; } = new();
    }
}