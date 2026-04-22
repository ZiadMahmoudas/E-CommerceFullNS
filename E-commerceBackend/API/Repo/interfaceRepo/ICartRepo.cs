using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.items;

namespace API.Repo.interfaceRepo
{
    public interface ICartRepo
    {
          Task<CartItem?> GetCartItemAsync(string userId, int productId);
        Task<CartItem?> GetCartItemByIdAsync(int id);
        Task<List<CartItem>> GetUserCartAsync(string userId);
        Task<CartItem> AddCartItemAsync(CartItem cartItem);
        Task UpdateCartItemAsync(CartItem cartItem);
        Task DeleteCartItemAsync(int id);
        Task ClearUserCartAsync(string userId);
        Task<int> GetCartItemsCountAsync(string userId);
    }
}