using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.paymentMethod
{
 public class UserPaymentMethod
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        public int PaymentMethodId { get; set; }
        
        // Card Details (Encrypted in real production)
        public string? CardHolderName { get; set; }
        
        public string? CardLastFourDigits { get; set; }
        
        public string? CardExpiryMonth { get; set; }
        
        public string? CardExpiryYear { get; set; }
        
        public string? CardType { get; set; } // Visa, Mastercard, etc.
        
        // Mobile Wallet Details
        public string? WalletPhoneNumber { get; set; }
        
        public string? WalletAccountName { get; set; }
        
        // General
        public bool IsDefault { get; set; }
        
        public string? NickName { get; set; } // "My Visa Card", "Work Card", etc.
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? LastUsedAt { get; set; }
        
        // Navigation
        [ForeignKey("PaymentMethodId")]
        public virtual PaymentMethod PaymentMethod { get; set; } = null!;
    }
}