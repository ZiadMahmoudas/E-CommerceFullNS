using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using API.enums;

namespace API.DTOS.CouponsDTo
{
   public class UpdateCouponDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Coupon code is required")]
        [StringLength(50, MinimumLength = 4)]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DiscountType DiscountType { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DiscountValue { get; set; }

        public decimal? MinimumOrderAmount { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public int? UsageLimit { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public CouponStatus Status { get; set; } // ✅ يمكن تغيير الحالة

        public List<int> ProductIds { get; set; } = new();
        public List<int> CategoryIds { get; set; } = new();
    }
}