using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.items;

namespace API.services.interfaceService
{
    public interface IWishlistService
    {
                Task<(bool success, string message, WishlistSummaryDto? data)> GetWishlistAsync(string userId);
        Task<(bool success, string message)> AddToWishlistAsync(string userId, AddToWishlistDto dto);
        Task<(bool success, string message)> RemoveFromWishlistAsync(string userId, int itemId);
        Task<(bool success, string message)> MoveAllToCartAsync(string userId);
        Task<(bool success, string message)> ClearWishlistAsync(string userId);
        Task<(bool success, string message, bool isInWishlist)> CheckProductInWishlistAsync(string userId, int productId);

    }
}