using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.paymentMethod
{
    public class CreatePaymentDto
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public string Method { get; set; } = string.Empty; // "creditCard", "debitCard", "paypal", "vodafoneCash", "googlePay"

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        // For Stripe (Credit/Debit Cards)
        public string? CardToken { get; set; }

        // For PayPal
        public string? PayPalOrderId { get; set; }

        // For Vodafone Cash
        public string? PhoneNumber { get; set; }
        public string? OTP { get; set; }

        // ✅ NEW: For Google Pay
        public string? GooglePayToken { get; set; }
    }
}