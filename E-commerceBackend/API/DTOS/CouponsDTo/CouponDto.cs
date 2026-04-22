using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.CouponsDTo
{
public class CouponDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // ✅ إرجاع كرقم للـ Frontend
        public int DiscountType { get; set; }
        public string DiscountTypeLabel { get; set; } = string.Empty;
        
        public decimal DiscountValue { get; set; }
        public decimal? MinimumOrderAmount { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public int? UsageLimit { get; set; }
        public int TimesUsed { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        
        // ✅ إرجاع كرقم للـ Frontend
        public int Status { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        
        public bool IsProductSpecific { get; set; }
        public bool IsCategorySpecific { get; set; }
        public List<int> ProductIds { get; set; } = new();
        public List<int> CategoryIds { get; set; } = new();
    }
}