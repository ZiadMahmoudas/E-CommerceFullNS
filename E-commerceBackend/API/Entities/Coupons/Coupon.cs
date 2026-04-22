using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.enums;

namespace API.Entities.Coupons
{
    public class Coupon
    {
         public int Id { get; set; }
        public string Code { get; set; } = string.Empty; // مثلاً: WINTER2025
        public string Description { get; set; } = string.Empty; // وصف الكوبون
        
        // نوع الخصم
        public DiscountType DiscountType { get; set; }
        
        // قيمة الخصم (نسبة أو مبلغ)
        public decimal DiscountValue { get; set; }
        
        // الحد الأدنى للطلب (مثلاً: لازم الطلب يكون أكتر من $100)
        public decimal? MinimumOrderAmount { get; set; }
        
        // الحد الأقصى للخصم (مثلاً: أقصى خصم $100 حتى لو النسبة أكتر)
        public decimal? MaxDiscountAmount { get; set; }
        
        // عدد مرات الاستخدام المسموحة
        public int? UsageLimit { get; set; } // null = غير محدود
        public int TimesUsed { get; set; } = 0;
        
        // صلاحية الكوبون
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }
        
        // هل الكوبون نشط؟
        public CouponStatus Status { get; set; } = CouponStatus.Active;
        
        // هل ينطبق على منتجات معينة؟
        public bool IsProductSpecific { get; set; } = false;
        
        // هل ينطبق على فئات معينة؟
        public bool IsCategorySpecific { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation Properties
        // public virtual ICollection<CouponProduct> CouponProducts { get; set; } = new List<CouponProduct>();
        // public virtual ICollection<CouponCategory> CouponCategories { get; set; } = new List<CouponCategory>();
        public virtual ICollection<CouponUsage> CouponUsages { get; set; } = new List<CouponUsage>();
    }
}