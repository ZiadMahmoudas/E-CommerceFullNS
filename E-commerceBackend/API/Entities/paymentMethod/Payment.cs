// API/Entities/paymentMethod/Payment.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.enums;

namespace API.Entities.paymentMethod
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        public PaymentMethods Method { get; set; }
        
        [Required]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        
        [Required]
        [MaxLength(3)]
        public string Currency { get; set; } = "USD";

        // Additional payment info
        [MaxLength(200)]
        public string? TransactionId { get; set; }
        
        [MaxLength(100)]
        public string? PayerEmail { get; set; }
        
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }
        
        [MaxLength(4)]
        public string? CardLast4 { get; set; }
        
        [MaxLength(50)]
        public string? CardBrand { get; set; }
        
        [MaxLength(500)]
        public string? ErrorMessage { get; set; }
        
        public string? PaymentGatewayResponse { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}