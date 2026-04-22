using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using API.enums;

namespace API.DTOS.CouponsDTo
{
    public class CreateCouponDto
    {
         [Required(ErrorMessage = "Coupon code is required")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Code must be between 4 and 50 characters")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Discount type is required")]
        public DiscountType DiscountType { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Discount value must be positive")]
        public decimal DiscountValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum order amount must be positive")]
        public decimal? MinimumOrderAmount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Max discount amount must be positive")]
        public decimal? MaxDiscountAmount { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Usage limit must be at least 1")]
        public int? UsageLimit { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public List<int> ProductIds { get; set; } = new();
        public List<int> CategoryIds { get; set; } = new();
        public List<string> SendToEmails { get; set; } = new();
    }
}