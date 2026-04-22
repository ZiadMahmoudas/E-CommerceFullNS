using API.Entities.order;
using API.enums;

public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;

        // Billing Address
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string StreetAddress { get; set; } = string.Empty;
        public string? Apartment { get; set; }
        public string City { get; set; } = string.Empty;
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string Country { get; set; } = "Egypt";

        // Order Amounts
        public decimal Subtotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        // Payment
        public PaymentMethods? PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string? CardLastFourDigits { get; set; }
        public string? VodafoneNumber { get; set; }
        public string? PayPalTransactionId { get; set; }
        
        // ✅ Store PaymentId but NO navigation
        public int? PaymentId { get; set; }

        // Promo Code
        public string? PromoCode { get; set; }
        public int? CouponId { get; set; }

        // Order Status
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Notes { get; set; }

        // ✅ Keep ONLY OrderItems navigation
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }