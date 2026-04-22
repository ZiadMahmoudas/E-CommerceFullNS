// using System;
// using System.Collections.Generic;
// using System.ComponentModel.DataAnnotations;
// using System.ComponentModel.DataAnnotations.Schema;
// using System.Linq;
// using System.Threading.Tasks;
// using API.enums;

// namespace API.Entities.paymentMethod
// {
//     public class PaymentTransaction
//     {
//          [Key]
//         public int Id { get; set; }
        
//         [Required]
//         public string TransactionNumber { get; set; } = string.Empty; // TXN-20251029-0001
        
//         [Required]
//         public int OrderId { get; set; }
        
//         [Required]
//         public string UserId { get; set; } = string.Empty;
        
//         [Required]
//         public int PaymentMethodId { get; set; }
        
//         [Required]
//         [Column(TypeName = "decimal(18,2)")]
//         public decimal Amount { get; set; }
        
//         [Required]
//         public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        
//         public string? TransactionReference { get; set; } // من بوابة الدفع الخارجية
        
//         public string? PaymentGatewayResponse { get; set; } // JSON response from gateway
        
//         public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
//         public DateTime? CompletedAt { get; set; }
        
//         public DateTime? FailedAt { get; set; }
        
//         public string? FailureReason { get; set; }
        
//         // Navigation
//         [ForeignKey("PaymentMethodId")]
//         public virtual PaymentMethod PaymentMethod { get; set; } = null!;
//     }
// }