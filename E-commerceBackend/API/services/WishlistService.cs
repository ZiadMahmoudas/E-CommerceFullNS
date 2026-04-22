// API/Services/Implementation/WishlistService.cs
using API.DTOS.items;
using API.Entities.items;
using API.Repo.interfaceRepo;
using API.services.interfaceService;

namespace API.Services.Implementation
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepo _wishlistRepo;
        private readonly ICartRepo _cartRepo;
        private readonly IProductRepo _productRepo;
        private readonly ILogger<WishlistService> _logger;

        public WishlistService(
            IWishlistRepo wishlistRepo,
            ICartRepo cartRepo,
            IProductRepo productRepo,
            ILogger<WishlistService> logger)
        {
            _wishlistRepo = wishlistRepo;
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _logger = logger;
        }

        public async Task<(bool success, string message, WishlistSummaryDto? data)> GetWishlistAsync(string userId)
        {
            try
            {
                var items = await _wishlistRepo.GetUserWishlistAsync(userId);
                
                var summary = new WishlistSummaryDto
                {
                    Items = items.Select(MapToWishlistItemDto).ToList(),
                    Count = items.Count
                };

                return (true, "Wishlist retrieved successfully", summary);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting wishlist: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message)> AddToWishlistAsync(string userId, AddToWishlistDto dto)
        {
            try
            {
                var product = await _productRepo.GetProductByIdAsync(dto.ProductId);
                
                if (product == null)
                    return (false, "Product not found");

                // Check if already in wishlist
                var existing = await _wishlistRepo.GetWishlistItemAsync(userId, dto.ProductId);
                
                if (existing != null)
                    return (false, "Product already in wishlist");

                var item = new WishlistItem
                {
                    UserId = userId,
                    ProductId = dto.ProductId
                };

                await _wishlistRepo.AddWishlistItemAsync(item);
                return (true, "Added to wishlist successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error adding to wishlist: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> RemoveFromWishlistAsync(string userId, int itemId)
        {
            try
            {
                var item = await _wishlistRepo.GetWishlistItemByIdAsync(itemId);
                
                if (item == null || item.UserId != userId)
                    return (false, "Wishlist item not found");

                await _wishlistRepo.DeleteWishlistItemAsync(itemId);
                return (true, "Item removed from wishlist");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing from wishlist: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> MoveAllToCartAsync(string userId)
        {
            try
            {
                var wishlistItems = await _wishlistRepo.GetUserWishlistAsync(userId);
                
                if (!wishlistItems.Any())
                    return (false, "Wishlist is empty");

                int movedCount = 0;
                var errors = new List<string>();

                foreach (var item in wishlistItems)
                {
                    var product = item.Product;
                    
                    if (!product.IsActive || product.Stock < 1)
                    {
                        errors.Add($"{product.Name} is not available");
                        continue;
                    }

                    // Check if already in cart
                    var cartItem = await _cartRepo.GetCartItemAsync(userId, product.Id);
                    
                    if (cartItem != null)
                    {
                        cartItem.Quantity += 1;
                        await _cartRepo.UpdateCartItemAsync(cartItem);
                    }
                    else
                    {
                        await _cartRepo.AddCartItemAsync(new CartItem
                        {
                            UserId = userId,
                            ProductId = product.Id,
                            Quantity = 1,
                            PriceAtAdd = product.Price
                        });
                    }

                    movedCount++;
                }

                // Clear wishlist
                await _wishlistRepo.ClearUserWishlistAsync(userId);

                var message = $"{movedCount} item(s) moved to cart";
                if (errors.Any())
                    message += $". Some items were unavailable: {string.Join(", ", errors)}";

                return (true, message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error moving to cart: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> ClearWishlistAsync(string userId)
        {
            try
            {
                await _wishlistRepo.ClearUserWishlistAsync(userId);
                return (true, "Wishlist cleared successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error clearing wishlist: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message, bool isInWishlist)> CheckProductInWishlistAsync(string userId, int productId)
        {
            try
            {
                var isInWishlist = await _wishlistRepo.IsProductInWishlistAsync(userId, productId);
                return (true, "", isInWishlist);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error checking wishlist: {ex.Message}");
                return (false, "An error occurred", false);
            }
        }

        private WishlistItemDto MapToWishlistItemDto(WishlistItem item)
        {
            var product = item.Product;
            var primaryImage = product.ProductImages.FirstOrDefault(i => i.IsPrimary) 
                             ?? product.ProductImages.FirstOrDefault();

            return new WishlistItemDto
            {
                Id = item.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                OldPrice = product.OldPrice,
                DiscountPercentage = product.DiscountPercentage,
                ImageUrl = primaryImage?.ImageUrl ?? product.ImageUrl,
                AddedAt = item.AddedAt
            };
        }
    }
}