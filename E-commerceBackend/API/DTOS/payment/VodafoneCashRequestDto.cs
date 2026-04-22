using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.paymentMethod
{
    public class VodafoneCashRequestDto
    {
         public string PhoneNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int OrderId { get; set; }
    }
}