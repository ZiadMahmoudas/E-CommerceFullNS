using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.services.interfaceService
{
    public interface IEmailServiceCoupons
    {
        Task<bool> SendCouponEmailAsync(string toEmail, string couponCode, string description, decimal discountValue);

    }
}