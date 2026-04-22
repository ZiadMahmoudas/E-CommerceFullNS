// // Services/AddressService.cs (محدث مع Logging)
// using API.Interfaces;
// using API.Entities.Address;
// using API.DTOs.Address;
// using Microsoft.Extensions.Logging;
// using API.DTOS.Address;

// namespace API.Services
// {
//     public class AddressService : IAddressService
//     {
//         private readonly IAddressRepository _addressRepository;
//         private readonly ILogger<AddressService> _logger;

//         public AddressService(IAddressRepository addressRepository, ILogger<AddressService> logger)
//         {
//             _addressRepository = addressRepository;
//             _logger = logger;
//         }

//         public async Task<AddressDto?> GetAddressByIdAsync(int id, string userId)
//         {
//             _logger.LogInformation("Getting address {AddressId} for user {UserId}", id, userId);
            
//             var address = await _addressRepository.GetAddressByIdAsync(id);
//             if (address == null || address.UserId != userId) 
//             {
//                 _logger.LogWarning("Address {AddressId} not found or user mismatch", id);
//                 return null;
//             }
            
//             return MapToDto(address);
//         }

//         public async Task<IEnumerable<AddressDto>> GetUserAddressesAsync(string userId)
//         {
//             _logger.LogInformation("Getting addresses for user {UserId}", userId);
            
//             var addresses = await _addressRepository.GetUserAddressesAsync(userId);
//             _logger.LogInformation("Found {Count} addresses for user {UserId}", addresses.Count(), userId);
            
//             return addresses.Select(MapToDto);
//         }

//         public async Task<AddressDto?> GetDefaultAddressAsync(string userId)
//         {
//             _logger.LogInformation("Getting default address for user {UserId}", userId);
            
//             var address = await _addressRepository.GetDefaultAddressAsync(userId);
//             if (address == null) 
//             {
//                 _logger.LogWarning("No default address found for user {UserId}", userId);
//                 return null;
//             }
            
//             return MapToDto(address);
//         }

//         public async Task<AddressDto> CreateAddressAsync(CreateAddressDto createAddressDto, string userId)
//         {
//             _logger.LogInformation("Creating address for user {UserId}", userId);
            
//             try
//             {
//                 var address = new Address
//                 {
//                     UserId = userId,
//                     FirstName = createAddressDto.FirstName?.Trim() ?? "",
//                     LastName = createAddressDto.LastName?.Trim() ?? "",
//                     Email = createAddressDto.Email?.Trim() ?? "",
//                     PhoneNumber = createAddressDto.PhoneNumber?.Trim() ?? "",
//                     StreetAddress = createAddressDto.StreetAddress?.Trim() ?? "",
//                     Apartment = createAddressDto.Apartment?.Trim(),
//                     City = createAddressDto.City?.Trim() ?? "",
//                     State = createAddressDto.State?.Trim(),
//                     ZipCode = createAddressDto.ZipCode?.Trim(),
//                     Country = createAddressDto.Country?.Trim() ?? "Egypt",
//                     IsDefault = createAddressDto.IsDefault,
//                     CreatedAt = DateTime.UtcNow
//                 };

//                 _logger.LogInformation("Address object created: {@Address}", address);
                
//                 var createdAddress = await _addressRepository.CreateAddressAsync(address);
//                 _logger.LogInformation("Address created successfully with ID: {AddressId}", createdAddress.Id);
                
//                 return MapToDto(createdAddress);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error creating address for user {UserId}", userId);
//                 throw;
//             }
//         }

//         public async Task<AddressDto?> UpdateAddressAsync(UpdateAddressDto updateAddressDto, string userId)
//         {
//             _logger.LogInformation("Updating address {AddressId} for user {UserId}", updateAddressDto.Id, userId);

//             // التحقق من ملكية العنوان
//             if (!await _addressRepository.UserOwnsAddressAsync(userId, updateAddressDto.Id))
//             {
//                 _logger.LogWarning("User {UserId} does not own address {AddressId}", userId, updateAddressDto.Id);
//                 return null;
//             }

//             var address = await _addressRepository.GetAddressByIdAsync(updateAddressDto.Id);
//             if (address == null) 
//             {
//                 _logger.LogWarning("Address {AddressId} not found", updateAddressDto.Id);
//                 return null;
//             }

//             // تحديث الخصائص
//             address.FirstName = updateAddressDto.FirstName?.Trim() ?? "";
//             address.LastName = updateAddressDto.LastName?.Trim() ?? "";
//             address.Email = updateAddressDto.Email?.Trim() ?? "";
//             address.PhoneNumber = updateAddressDto.PhoneNumber?.Trim() ?? "";
//             address.StreetAddress = updateAddressDto.StreetAddress?.Trim() ?? "";
//             address.Apartment = updateAddressDto.Apartment?.Trim();
//             address.City = updateAddressDto.City?.Trim() ?? "";
//             address.State = updateAddressDto.State?.Trim();
//             address.ZipCode = updateAddressDto.ZipCode?.Trim();
//             address.Country = updateAddressDto.Country?.Trim() ?? "Egypt";
//             address.IsDefault = updateAddressDto.IsDefault;
//             address.UpdatedAt = DateTime.UtcNow;

//             try
//             {
//                 var updatedAddress = await _addressRepository.UpdateAddressAsync(address);
//                 _logger.LogInformation("Address {AddressId} updated successfully", updateAddressDto.Id);
                
//                 return MapToDto(updatedAddress);
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error updating address {AddressId}", updateAddressDto.Id);
//                 throw;
//             }
//         }

//         public async Task<bool> DeleteAddressAsync(int id, string userId)
//         {
//             _logger.LogInformation("Deleting address {AddressId} for user {UserId}", id, userId);

//             // التحقق من ملكية العنوان
//             if (!await _addressRepository.UserOwnsAddressAsync(userId, id))
//             {
//                 _logger.LogWarning("User {UserId} does not own address {AddressId}", userId, id);
//                 return false;
//             }

//             try
//             {
//                 var result = await _addressRepository.DeleteAddressAsync(id);
//                 _logger.LogInformation("Address {AddressId} deleted: {Result}", id, result);
                
//                 return result;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error deleting address {AddressId}", id);
//                 throw;
//             }
//         }

//         public async Task<bool> SetDefaultAddressAsync(int addressId, string userId)
//         {
//             _logger.LogInformation("Setting address {AddressId} as default for user {UserId}", addressId, userId);

//             // التحقق من ملكية العنوان
//             if (!await _addressRepository.UserOwnsAddressAsync(userId, addressId))
//             {
//                 _logger.LogWarning("User {UserId} does not own address {AddressId}", userId, addressId);
//                 return false;
//             }

//             try
//             {
//                 var result = await _addressRepository.SetDefaultAddressAsync(userId, addressId);
//                 _logger.LogInformation("Address {AddressId} set as default: {Result}", addressId, result);
                
//                 return result;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error setting address {AddressId} as default", addressId);
//                 throw;
//             }
//         }

//         private AddressDto MapToDto(Address address)
//         {
//             return new AddressDto
//             {
//                 Id = address.Id,
//                 FirstName = address.FirstName,
//                 LastName = address.LastName,
//                 Email = address.Email,
//                 PhoneNumber = address.PhoneNumber,
//                 StreetAddress = address.StreetAddress,
//                 Apartment = address.Apartment,
//                 City = address.City,
//                 State = address.State,
//                 ZipCode = address.ZipCode,
//                 Country = address.Country,
//                 IsDefault = address.IsDefault,
//                 CreatedAt = address.CreatedAt
//             };
//         }
//     }
// }