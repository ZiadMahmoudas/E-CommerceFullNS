using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.items;

namespace API.Repo.interfaceRepo
{
    public interface IWishlistRepo
    {
         Task<WishlistItem?> GetWishlistItemAsync(string userId, int productId);
        Task<WishlistItem?> GetWishlistItemByIdAsync(int id);
        Task<List<WishlistItem>> GetUserWishlistAsync(string userId);
        Task<WishlistItem> AddWishlistItemAsync(WishlistItem item);
        Task DeleteWishlistItemAsync(int id);
        Task ClearUserWishlistAsync(string userId);
        Task<int> GetWishlistItemsCountAsync(string userId);
        Task<bool> IsProductInWishlistAsync(string userId, int productId);
    }
}