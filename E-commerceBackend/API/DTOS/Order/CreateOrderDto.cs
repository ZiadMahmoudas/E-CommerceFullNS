using System.ComponentModel.DataAnnotations;

namespace API.DTOS.Order
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street address is required")]
        [StringLength(200)]
        public string StreetAddress { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Apartment { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [StringLength(100)]
        public string? State { get; set; }

        [StringLength(20)]
        public string? ZipCode { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100)]
        public string Country { get; set; } = "Egypt";

        // ✅ FIXED: Make payment info optional (will be set after payment)
        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        [StringLength(4)]
        public string? CardLastFourDigits { get; set; }

        [Phone]
        public string? VodafoneNumber { get; set; }

        // ✅ FIXED: Remove PaymentTransactionId from here - it will come from payment service
        [StringLength(50)]
        public string? PromoCode { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // ✅ FIXED: Add shipping address same as billing (optional)
        public bool UseSameAddressForShipping { get; set; } = true;
        
        public ShippingAddressDto? ShippingAddress { get; set; }
    }

    public class ShippingAddressDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? StreetAddress { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
    }
}