using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.products;
using API.Entities.Products;

namespace API.Repo.interfaceRepo
{
    public interface IProductRepo
    {
         Task<Product?> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllProductsAsync();
        Task<List<Product>> GetFilteredProductsAsync(ProductFilterDto filter);
        Task<List<Product>> GetBestSellersAsync(int count = 10);
        Task<List<Product>> GetFlashSalesAsync(int count = 10);
        Task<List<Product>> GetFeaturedProductsAsync(int count = 10);
        Task<List<Product>> GetNewArrivalsAsync(int count = 10);
        Task<Product> CreateProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<bool> ProductExistsAsync(string name);

        // Categories
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<Category> CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
        Task<bool> CategoryExistsAsync(string name);

        // Product Images
        Task<ProductImage> AddProductImageAsync(ProductImage image);
        Task DeleteProductImageAsync(int id);
        Task<List<ProductImage>> GetProductImagesAsync(int productId);

        // Product Features
        Task AddProductFeaturesAsync(List<ProductFeature> features);
        Task DeleteProductFeaturesAsync(int productId);
         Task<ProductImage?> GetProductImageByIdAsync(int imageId);
    }
}