using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.items;

namespace API.services.interfaceService
{
    public interface ICartService
    {
         Task<(bool success, string message, CartSummaryDto? data)> GetCartAsync(string userId);
        Task<(bool success, string message, CartItemDto? data)> AddToCartAsync(string userId, AddToCartDto dto);
        Task<(bool success, string message)> UpdateCartItemAsync(string userId, int itemId, UpdateCartItemDto dto);
        Task<(bool success, string message)> RemoveFromCartAsync(string userId, int itemId);
        Task<(bool success, string message)> ClearCartAsync(string userId);
        Task<(bool success, string message, int count)> GetCartCountAsync(string userId);
    }
}