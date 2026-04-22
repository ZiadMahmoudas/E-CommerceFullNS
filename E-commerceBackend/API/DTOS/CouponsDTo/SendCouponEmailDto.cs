using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.CouponsDTo
{
    public class SendCouponEmailDto
    {
        [Required]
        public string CouponCode { get; set; } = string.Empty;
        
        [Required]
        [MinLength(1)]
        public List<string> Emails { get; set; } = new();
    }
}