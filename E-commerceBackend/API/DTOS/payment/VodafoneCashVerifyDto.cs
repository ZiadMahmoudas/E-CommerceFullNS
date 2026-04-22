using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.paymentMethod
{
    public class VodafoneCashVerifyDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string OTP { get; set; } = string.Empty;
        public int PaymentId { get; set; }
    }
}