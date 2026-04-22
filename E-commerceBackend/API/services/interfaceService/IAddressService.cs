// // Interfaces/IAddressService.cs
// using API.DTOs.Address;
// using API.DTOS.Address;

// namespace API.Interfaces
// {
//     public interface IAddressService
//     {
//     Task<AddressDto?> GetAddressByIdAsync(int id, string userId);
//         Task<IEnumerable<AddressDto>> GetUserAddressesAsync(string userId);
//         Task<AddressDto?> GetDefaultAddressAsync(string userId);
//         Task<AddressDto> CreateAddressAsync(CreateAddressDto createAddressDto, string userId);
//         Task<AddressDto?> UpdateAddressAsync(UpdateAddressDto updateAddressDto, string userId);
//         Task<bool> DeleteAddressAsync(int id, string userId);
//         Task<bool> SetDefaultAddressAsync(int addressId, string userId);
//     }
// }