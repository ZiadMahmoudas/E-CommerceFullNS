using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.Coupons
{
    public class CouponUsage
    {
           public int Id { get; set; }
        public int CouponId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal OrderAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime UsedAt { get; set; } = DateTime.UtcNow;
        
        public virtual Coupon Coupon { get; set; } = null!;
    }
}