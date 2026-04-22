// API/Controllers/CartController.cs
using API.DTOS.items;
using API.services.interfaceService;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private string GetUserId() => User?.Identity?.Name ?? "guest"; // Adjust based on your auth

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var (success, message, data) = await _cartService.GetCartAsync(GetUserId());
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { cart = data, message });
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            var (success, message, data) = await _cartService.AddToCartAsync(GetUserId(), dto);
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { item = data, message });
        }

        [HttpPut("{itemId}")]
        public async Task<IActionResult> UpdateCartItem(int itemId, [FromBody] UpdateCartItemDto dto)
        {
            var (success, message) = await _cartService.UpdateCartItemAsync(GetUserId(), itemId, dto);
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpDelete("{itemId}")]
        public async Task<IActionResult> RemoveFromCart(int itemId)
        {
            var (success, message) = await _cartService.RemoveFromCartAsync(GetUserId(), itemId);
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var (success, message) = await _cartService.ClearCartAsync(GetUserId());
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetCartCount()
        {
                   var (success, message, count) = await _cartService.GetCartCountAsync(GetUserId());
            
            if (!success)
                return BadRequest(new { message });

            return Ok(new { count, message });
        }
    }
}