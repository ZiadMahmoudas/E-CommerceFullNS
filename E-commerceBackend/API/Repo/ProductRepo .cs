using API.Database;
using API.DTOS.products;
using API.Entities.Products;
using API.Repo.interfaceRepo;
using Microsoft.EntityFrameworkCore;

namespace API.Repo
{
 public class ProductRepo : IProductRepo
    {
        private readonly DataContext _context;

        public ProductRepo(DataContext context)
        {
            _context = context;
        }

        // ==================== Products ====================
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductFeatures)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Product>> GetFilteredProductsAsync(ProductFilterDto filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive)
                .AsQueryable();

            // Filter by categories
            if (filter.CategoryIds != null && filter.CategoryIds.Any())
            {
                query = query.Where(p => filter.CategoryIds.Contains(p.CategoryId));
            }

            // Filter by price range
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            }

            // Filter by flags
            if (filter.IsBestSeller.HasValue && filter.IsBestSeller.Value)
            {
                query = query.Where(p => p.IsBestSeller);
            }

            if (filter.IsFlashSale.HasValue && filter.IsFlashSale.Value)
            {
                query = query.Where(p => p.IsFlashSale);
            }

            if (filter.IsFeatured.HasValue && filter.IsFeatured.Value)
            {
                query = query.Where(p => p.IsFeatured);
            }

            if (filter.IsNewArrival.HasValue && filter.IsNewArrival.Value)
            {
                query = query.Where(p => p.IsNewArrival);
            }

            // Search
            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                query = query.Where(p => 
                    p.Name.Contains(filter.SearchTerm) || 
                    p.Description.Contains(filter.SearchTerm));
            }

            // Pagination
            return await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        public async Task<List<Product>> GetBestSellersAsync(int count = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive && p.IsBestSeller)
                .OrderByDescending(p => p.ReviewsCount)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Product>> GetFlashSalesAsync(int count = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive && p.IsFlashSale)
                .OrderByDescending(p => p.DiscountPercentage)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Product>> GetFeaturedProductsAsync(int count = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive && p.IsFeatured)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Product>> GetNewArrivalsAsync(int count = 10)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.IsActive && p.IsNewArrival)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

public async Task<ProductImage?> GetProductImageByIdAsync(int imageId)
{
    return await _context.ProductImages
        .Include(pi => pi.Product)
        .FirstOrDefaultAsync(pi => pi.Id == imageId);
}
        public async Task UpdateProductAsync(Product product)
        {
            product.UpdatedAt = DateTime.UtcNow;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ProductExistsAsync(string name)
        {
            return await _context.Products.AnyAsync(p => p.Name.ToLower() == name.ToLower());
        }

        // ==================== Categories ====================
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category> CreateCategoryAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            category.UpdatedAt = DateTime.UtcNow;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CategoryExistsAsync(string name)
        {
            return await _context.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower());
        }

        // ==================== Product Images ====================
        public async Task<ProductImage> AddProductImageAsync(ProductImage image)
        {
            _context.ProductImages.Add(image);
            await _context.SaveChangesAsync();
            return image;
        }

        public async Task DeleteProductImageAsync(int id)
        {
            var image = await _context.ProductImages.FindAsync(id);
            if (image != null)
            {
                _context.ProductImages.Remove(image);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ProductImage>> GetProductImagesAsync(int productId)
        {
            return await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .OrderBy(pi => pi.DisplayOrder)
                .ToListAsync();
        }

        // ==================== Product Features ====================
        public async Task AddProductFeaturesAsync(List<ProductFeature> features)
        {
            _context.ProductFeatures.AddRange(features);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductFeaturesAsync(int productId)
        {
            var features = await _context.ProductFeatures
                .Where(pf => pf.ProductId == productId)
                .ToListAsync();
            
            _context.ProductFeatures.RemoveRange(features);
            await _context.SaveChangesAsync();
        }
    }
}