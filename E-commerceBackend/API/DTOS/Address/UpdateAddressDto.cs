using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.Address
{
    public class UpdateAddressDto
    {
         [Required]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(200)]
        public string StreetAddress { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? Apartment { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string City { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? State { get; set; }
        
        [MaxLength(20)]
        public string? ZipCode { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Country { get; set; } = "Egypt";
        
        public bool IsDefault { get; set; } = false;
    }
}