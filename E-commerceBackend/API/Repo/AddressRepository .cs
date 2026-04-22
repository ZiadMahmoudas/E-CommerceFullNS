// // Repositories/AddressRepository.cs
// using API.Entities.Address;
// using API.Interfaces;
// using Microsoft.EntityFrameworkCore;
// using API.Database;

// namespace API.Repositories
// {
//     public class AddressRepository : IAddressRepository
//     {
//         private readonly DataContext _context;

//         public AddressRepository(DataContext context)
//         {
//             _context = context;
//         }

//         public async Task<Address?> GetAddressByIdAsync(int id)
//         {
//             return await _context.Addresses
//                 .FirstOrDefaultAsync(a => a.Id == id);
//         }

//         public async Task<IEnumerable<Address>> GetUserAddressesAsync(string userId)
//         {
//             return await _context.Addresses
//                 .Where(a => a.UserId == userId)
//                 .OrderByDescending(a => a.IsDefault)
//                 .ThenByDescending(a => a.CreatedAt)
//                 .ToListAsync();
//         }

//         public async Task<Address?> GetDefaultAddressAsync(string userId)
//         {
//             return await _context.Addresses
//                 .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault);
//         }

//         public async Task<Address> CreateAddressAsync(Address address)
//         {
//             // إذا كان العنوان الجديد default، إلغاء default من العناوين القديمة
//             if (address.IsDefault)
//             {
//                 await ClearDefaultAddressAsync(address.UserId);
//             }

//             _context.Addresses.Add(address);
//             await _context.SaveChangesAsync();
            
//             return address;
//         }

//         public async Task<Address> UpdateAddressAsync(Address address)
//         {
//             // إذا تم تعيين العنوان كـ default، إلغاء default من العناوين الأخرى
//             if (address.IsDefault)
//             {
//                 await ClearDefaultAddressAsync(address.UserId, address.Id);
//             }

//             _context.Addresses.Update(address);
//             await _context.SaveChangesAsync();
            
//             return address;
//         }

//         public async Task<bool> DeleteAddressAsync(int id)
//         {
//             var address = await GetAddressByIdAsync(id);
//             if (address == null) return false;

//             _context.Addresses.Remove(address);
//             await _context.SaveChangesAsync();
            
//             return true;
//         }

//         public async Task<bool> SetDefaultAddressAsync(string userId, int addressId)
//         {
//             // إلغاء default من كل العناوين
//             await ClearDefaultAddressAsync(userId);

//             // تعيين العنوان الجديد كـ default
//             var address = await GetAddressByIdAsync(addressId);
//             if (address == null || address.UserId != userId) return false;

//             address.IsDefault = true;
//             address.UpdatedAt = DateTime.UtcNow;
            
//             await _context.SaveChangesAsync();
            
//             return true;
//         }

//         public async Task<bool> UserOwnsAddressAsync(string userId, int addressId)
//         {
//             return await _context.Addresses
//                 .AnyAsync(a => a.Id == addressId && a.UserId == userId);
//         }

//         // Helper method لإلغاء default من كل العناوين
//         private async Task ClearDefaultAddressAsync(string userId, int? excludeId = null)
//         {
//             var defaultAddresses = await _context.Addresses
//                 .Where(a => a.UserId == userId && a.IsDefault)
//                 .ToListAsync();

//             if (excludeId.HasValue)
//             {
//                 defaultAddresses = defaultAddresses.Where(a => a.Id != excludeId.Value).ToList();
//             }

//             foreach (var addr in defaultAddresses)
//             {
//                 addr.IsDefault = false;
//                 addr.UpdatedAt = DateTime.UtcNow;
//             }

//             if (defaultAddresses.Any())
//             {
//                 await _context.SaveChangesAsync();
//             }
//         }
//     }
// }