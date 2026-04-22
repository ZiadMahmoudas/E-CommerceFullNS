using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.paymentMethod
{
 public class PaymentMethod
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty; // CreditCard, DebitCard, PayPal, VodafoneCash, etc.
        
        [Required]
        public string DisplayName { get; set; } = string.Empty; // "Credit Card", "Vodafone Cash"
        
        public string? IconClass { get; set; } // Font awesome icon or image path
        
        public string? IconUrl { get; set; } // Image URL for payment method logo
        
        public bool IsActive { get; set; } = true;
        
        public int DisplayOrder { get; set; } // For ordering in UI
        
        public bool RequiresCardDetails { get; set; } // true for credit/debit cards
        
        public bool RequiresPhoneNumber { get; set; } // true for mobile wallets
        
        public string? Description { get; set; } // Additional info about payment method
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}