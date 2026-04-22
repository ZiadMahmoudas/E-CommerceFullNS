// // Interfaces/IAddressRepository.cs
// using API.Entities.Address;
// using API.DTOs.Address;

// namespace API.Interfaces
// {
//     public interface IAddressRepository
//     {
//         Task<Address?> GetAddressByIdAsync(int id);
//         Task<IEnumerable<Address>> GetUserAddressesAsync(string userId);
//         Task<Address?> GetDefaultAddressAsync(string userId);
//         Task<Address> CreateAddressAsync(Address address);
//         Task<Address> UpdateAddressAsync(Address address);
//         Task<bool> DeleteAddressAsync(int id);
//         Task<bool> SetDefaultAddressAsync(string userId, int addressId);
//         Task<bool> UserOwnsAddressAsync(string userId, int addressId);
//     }
// }