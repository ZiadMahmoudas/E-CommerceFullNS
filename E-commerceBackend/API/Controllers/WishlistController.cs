// API/Controllers/WishlistController.cs
using API.DTOS.items;
using API.services.interfaceService;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        private string GetUserId() => User?.Identity?.Name ?? "guest";

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var (success, message, data) = await _wishlistService.GetWishlistAsync(GetUserId());
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { wishlist = data, message });
        }

        [HttpPost]
        public async Task<IActionResult> AddToWishlist([FromBody] AddToWishlistDto dto)
        {
            var (success, message) = await _wishlistService.AddToWishlistAsync(GetUserId(), dto);
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpDelete("{itemId}")]
        public async Task<IActionResult> RemoveFromWishlist(int itemId)
        {
            var (success, message) = await _wishlistService.RemoveFromWishlistAsync(GetUserId(), itemId);
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpPost("move-all-to-cart")]
        public async Task<IActionResult> MoveAllToCart()
        {
            var (success, message) = await _wishlistService.MoveAllToCartAsync(GetUserId());
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpDelete]
        public async Task<IActionResult> ClearWishlist()
        {
            var (success, message) = await _wishlistService.ClearWishlistAsync(GetUserId());
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpGet("check/{productId}")]
        public async Task<IActionResult> CheckProductInWishlist(int productId)
        {
            var (success, message, isInWishlist) = await _wishlistService.CheckProductInWishlistAsync(GetUserId(), productId);
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { isInWishlist });
        }
    }
}