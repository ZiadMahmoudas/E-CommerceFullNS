// DTOs/Address/AddressDto.cs
namespace API.DTOs.Address
{
    public class AddressDto
    {
        public int Id { get; set; }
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
        public bool IsDefault { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }
}