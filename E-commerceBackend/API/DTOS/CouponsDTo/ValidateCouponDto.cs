using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.CouponsDTo
{
    public class ValidateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public decimal OrderAmount { get; set; }
        public List<int> ProductIds { get; set; } = new();
    }
}