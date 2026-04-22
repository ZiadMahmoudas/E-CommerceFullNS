// // Controllers/AddressController.cs (الحل الأبسط)
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Authorization;
// using System.Security.Claims;
// using API.Interfaces;
// using API.DTOs.Address;
// using API.DTOS.Address;

// namespace API.Controllers
// {
//     [Authorize]
//     [ApiController]
//     [Route("api/[controller]")]
//     public class AddressController : ControllerBase
//     {
//         private readonly IAddressService _addressService;

//         public AddressController(IAddressService addressService)
//         {
//             _addressService = addressService;
//         }

//         [HttpGet]
//         public async Task<ActionResult<IEnumerable<AddressDto>>> GetUserAddresses()
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var addresses = await _addressService.GetUserAddressesAsync(userId);
//             return Ok(new { addresses });
//         }

//         [HttpGet("{id}")]
//         public async Task<ActionResult<AddressDto>> GetAddress(int id)
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var address = await _addressService.GetAddressByIdAsync(id, userId);
            
//             if (address == null) return NotFound(new { message = "Address not found" });
            
//             return Ok(new { address });
//         }

//         [HttpGet("default")]
//         public async Task<ActionResult<AddressDto>> GetDefaultAddress()
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var address = await _addressService.GetDefaultAddressAsync(userId);
            
//             if (address == null) return NotFound(new { message = "No default address found" });
            
//             return Ok(new { address });
//         }

//         [HttpPost]
//         public async Task<ActionResult<AddressDto>> CreateAddress(CreateAddressDto createAddressDto)
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var address = await _addressService.CreateAddressAsync(createAddressDto, userId);
            
//             return CreatedAtAction(
//                 nameof(GetAddress), 
//                 new { id = address.Id }, 
//                 new { address, message = "Address created successfully" }
//             );
//         }

//         [HttpPut]
//         public async Task<ActionResult<AddressDto>> UpdateAddress(UpdateAddressDto updateAddressDto)
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var address = await _addressService.UpdateAddressAsync(updateAddressDto, userId);
            
//             if (address == null) return NotFound(new { message = "Address not found" });
            
//             return Ok(new { address, message = "Address updated successfully" });
//         }

//         [HttpDelete("{id}")]
//         public async Task<ActionResult> DeleteAddress(int id)
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var result = await _addressService.DeleteAddressAsync(id, userId);
            
//             if (!result) return NotFound(new { message = "Address not found" });
            
//             return Ok(new { message = "Address deleted successfully" });
//         }

//         [HttpPatch("{id}/set-default")]
//         public async Task<ActionResult> SetDefaultAddress(int id)
//         {
//             var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//             if (string.IsNullOrEmpty(userId))
//                 return Unauthorized(new { message = "User not authenticated" });

//             var result = await _addressService.SetDefaultAddressAsync(id, userId);
            
//             if (!result) return NotFound(new { message = "Address not found" });
            
//             return Ok(new { message = "Default address set successfully" });
//         }
//     }
// }