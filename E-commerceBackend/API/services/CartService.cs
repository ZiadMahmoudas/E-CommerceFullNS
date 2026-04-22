// API/Services/Implementation/CartService.cs
using API.DTOS.items;
using API.Entities.items;
using API.Repo.interfaceRepo;
using API.services.interfaceService;

namespace API.Services.Implementation
{
    public class CartService : ICartService
    {
        private readonly ICartRepo _cartRepo;
        private readonly IProductRepo _productRepo;
        private readonly ILogger<CartService> _logger;

        public CartService(
            ICartRepo cartRepo,
            IProductRepo productRepo,
            ILogger<CartService> logger)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _logger = logger;
        }

        public async Task<(bool success, string message, CartSummaryDto? data)> GetCartAsync(string userId)
        {
            try
            {
                var cartItems = await _cartRepo.GetUserCartAsync(userId);
                
                var summary = new CartSummaryDto
                {
                    Items = cartItems.Select(MapToCartItemDto).ToList(),
                    ItemsCount = cartItems.Sum(c => c.Quantity)
                };

                summary.Subtotal = summary.Items.Sum(i => i.Subtotal);
                summary.Total = summary.Subtotal + summary.ShippingCost;

                return (true, "Cart retrieved successfully", summary);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting cart: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message, CartItemDto? data)> AddToCartAsync(string userId, AddToCartDto dto)
        {
            try
            {
                var product = await _productRepo.GetProductByIdAsync(dto.ProductId);
                
                if (product == null)
                    return (false, "Product not found", null);

                if (!product.IsActive)
                    return (false, "Product is not available", null);

                if (product.Stock < dto.Quantity)
                    return (false, $"Only {product.Stock} items available", null);

                // Check if already in cart
                var existing = await _cartRepo.GetCartItemAsync(userId, dto.ProductId);
                
                if (existing != null)
                {
                    // Update quantity
                    existing.Quantity += dto.Quantity;
                    
                    if (existing.Quantity > product.Stock)
                        return (false, $"Cannot add more than {product.Stock} items", null);

                    await _cartRepo.UpdateCartItemAsync(existing);
                    return (true, "Cart updated successfully", MapToCartItemDto(existing));
                }

                // Add new item
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    PriceAtAdd = product.Price
                };

                var added = await _cartRepo.AddCartItemAsync(cartItem);
                var itemWithProduct = await _cartRepo.GetCartItemByIdAsync(added.Id);
                
                return (true, "Added to cart successfully", MapToCartItemDto(itemWithProduct!));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding to cart: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message)> UpdateCartItemAsync(string userId, int itemId, UpdateCartItemDto dto)
        {
            try
            {
                var cartItem = await _cartRepo.GetCartItemByIdAsync(itemId);
                
                if (cartItem == null || cartItem.UserId != userId)
                    return (false, "Cart item not found");

                if (dto.Quantity < 1)
                    return (false, "Quantity must be at least 1");

                if (dto.Quantity > cartItem.Product.Stock)
                    return (false, $"Only {cartItem.Product.Stock} items available");

                cartItem.Quantity = dto.Quantity;
                await _cartRepo.UpdateCartItemAsync(cartItem);

                return (true, "Cart updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating cart: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> RemoveFromCartAsync(string userId, int itemId)
        {
            try
            {
                var cartItem = await _cartRepo.GetCartItemByIdAsync(itemId);
                
                if (cartItem == null || cartItem.UserId != userId)
                    return (false, "Cart item not found");

                await _cartRepo.DeleteCartItemAsync(itemId);
                return (true, "Item removed from cart");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing from cart: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> ClearCartAsync(string userId)
        {
            try
            {
                await _cartRepo.ClearUserCartAsync(userId);
                return (true, "Cart cleared successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error clearing cart: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message, int count)> GetCartCountAsync(string userId)
        {
            try
            {
                var count = await _cartRepo.GetCartItemsCountAsync(userId);
                return (true, "Count retrieved", count);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting cart count: {ex.Message}");
                return (false, "An error occurred", 0);
            }
        }

        private CartItemDto MapToCartItemDto(CartItem item)
        {
            var product = item.Product;
            var primaryImage = product.ProductImages.FirstOrDefault(i => i.IsPrimary) 
                             ?? product.ProductImages.FirstOrDefault();

            return new CartItemDto
            {
                Id = item.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                OldPrice = product.OldPrice,
                DiscountPercentage = product.DiscountPercentage,
                Quantity = item.Quantity,
                Subtotal = product.Price * item.Quantity,
                ImageUrl = primaryImage?.ImageUrl ?? product.ImageUrl,
                Stock = product.Stock
            };
        }
    }
}