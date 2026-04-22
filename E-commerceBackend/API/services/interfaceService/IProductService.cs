
using API.DTOS.products;

namespace API.services.interfaceService
{
    public interface IProductService
    {
        
 Task<(bool success, string message, ProductDto? data)> GetProductByIdAsync(int id);
        Task<(bool success, string message, List<ProductDto> data)> GetAllProductsAsync();
        Task<(bool success, string message, List<ProductDto> data)> GetFilteredProductsAsync(ProductFilterDto filter);
        Task<(bool success, string message, List<ProductDto> data)> GetBestSellersAsync(int count = 10);
        Task<(bool success, string message, List<ProductDto> data)> GetFlashSalesAsync(int count = 10);
        Task<(bool success, string message, List<ProductDto> data)> GetFeaturedProductsAsync(int count = 10);
        Task<(bool success, string message, List<ProductDto> data)> GetNewArrivalsAsync(int count = 10);
        Task<(bool success, string message, ProductDto? data)> CreateProductAsync(CreateProductDto dto);
        Task<(bool success, string message)> UpdateProductAsync(UpdateProductDto dto);
        Task<(bool success, string message)> DeleteProductAsync(int id);
        Task<(bool success, string message)> UploadProductImageAsync(int productId, IFormFile file, bool isPrimary = false);
        Task<(bool success, string message)> DeleteProductImageAsync(int imageId);

        // Categories
        Task<(bool success, string message, CategoryDto? data)> GetCategoryByIdAsync(int id);
        Task<(bool success, string message, List<CategoryDto> data)> GetAllCategoriesAsync();
        Task<(bool success, string message, CategoryDto? data)> CreateCategoryAsync(CreateCategoryDto dto);
        Task<(bool success, string message)> UpdateCategoryAsync(UpdateCategoryDto dto);
        Task<(bool success, string message)> DeleteCategoryAsync(int id);
           Task<(bool success, string message)> SetImageAsPrimaryAsync(int imageId);
    Task<(bool success, string message, List<ProductImageDto> data)> GetProductImagesAsync(int productId);
    }
}