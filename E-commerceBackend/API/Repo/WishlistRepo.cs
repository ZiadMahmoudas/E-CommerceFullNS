// API/Repo/WishlistRepo.cs
using API.Database;
using API.Entities.items;
using API.Repo.interfaceRepo;
using Microsoft.EntityFrameworkCore;

namespace API.Repo
{
    public class WishlistRepo : IWishlistRepo
    {
        private readonly DataContext _context;

        public WishlistRepo(DataContext context)
        {
            _context = context;
        }

        public async Task<WishlistItem?> GetWishlistItemAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                    .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
        }

        public async Task<WishlistItem?> GetWishlistItemByIdAsync(int id)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                    .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<List<WishlistItem>> GetUserWishlistAsync(string userId)
        {
            return await _context.WishlistItems
                .Include(w => w.Product)
                    .ThenInclude(p => p.ProductImages)
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }

        public async Task<WishlistItem> AddWishlistItemAsync(WishlistItem item)
        {
            _context.WishlistItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task DeleteWishlistItemAsync(int id)
        {
            var item = await _context.WishlistItems.FindAsync(id);
            if (item != null)
            {
                _context.WishlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearUserWishlistAsync(string userId)
        {
            var items = await _context.WishlistItems
                .Where(w => w.UserId == userId)
                .ToListAsync();
            
            _context.WishlistItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetWishlistItemsCountAsync(string userId)
        {
            return await _context.WishlistItems
                .CountAsync(w => w.UserId == userId);
        }

        public async Task<bool> IsProductInWishlistAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);
        }
    }
}