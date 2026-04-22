// API/Services/Interfaces/IProductService.cs
using API.DTOS.products;
using API.Entities;
using API.Entities.Products;
using API.Repo.interfaceRepo;
using API.services.interfaceService;

namespace API.Services.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        private readonly ILogger<ProductService> _logger;
        private readonly ICloudinaryService _cloudinaryService;

        public ProductService(
            IProductRepo productRepo,
            ILogger<ProductService> logger,
            ICloudinaryService cloudinaryService
        )
        {
            _productRepo = productRepo;
            _logger = logger;
            _cloudinaryService = cloudinaryService;
        }

        // ==================== Products ====================
        public async Task<(bool success, string message, ProductDto? data)> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _productRepo.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    return (false, "Product not found", null);
                }

                var productDto = MapToProductDto(product);
                return (true, "Product retrieved successfully", productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting product: {ex.Message}");
                return (false, "An error occurred while retrieving product", null);
            }
        }

        public async Task<(bool success, string message, List<ProductDto> data)> GetAllProductsAsync()
        {
            try
            {
                var products = await _productRepo.GetAllProductsAsync();
                var productDtos = products.Select(MapToProductDto).ToList();
                
                return (true, "Products retrieved successfully", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting products: {ex.Message}");
                return (false, "An error occurred while retrieving products", new List<ProductDto>());
            }
        }

        public async Task<(bool success, string message, List<ProductDto> data)> GetFilteredProductsAsync(ProductFilterDto filter)
        {
            try
            {
                var products = await _productRepo.GetFilteredProductsAsync(filter);
                var productDtos = products.Select(MapToProductDto).ToList();
                
                return (true, "Products retrieved successfully", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error filtering products: {ex.Message}");
                return (false, "An error occurred while filtering products", new List<ProductDto>());
            }
        }

        public async Task<(bool success, string message, List<ProductDto> data)> GetBestSellersAsync(int count = 10)
        {
            try
            {
                var products = await _productRepo.GetBestSellersAsync(count);
                var productDtos = products.Select(MapToProductDto).ToList();
                
                return (true, "Best sellers retrieved successfully", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting best sellers: {ex.Message}");
                return (false, "An error occurred", new List<ProductDto>());
            }
        }

        public async Task<(bool success, string message, List<ProductDto> data)> GetFlashSalesAsync(int count = 10)
        {
            try
            {
                var products = await _productRepo.GetFlashSalesAsync(count);
                var productDtos = products.Select(MapToProductDto).ToList();
                
                return (true, "Flash sales retrieved successfully", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting flash sales: {ex.Message}");
                return (false, "An error occurred", new List<ProductDto>());
            }
        }

        public async Task<(bool success, string message, List<ProductDto> data)> GetFeaturedProductsAsync(int count = 10)
        {
            try
            {
                var products = await _productRepo.GetFeaturedProductsAsync(count);
                var productDtos = products.Select(MapToProductDto).ToList();
                
                return (true, "Featured products retrieved successfully", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting featured products: {ex.Message}");
                return (false, "An error occurred", new List<ProductDto>());
            }
        }

        public async Task<(bool success, string message, List<ProductDto> data)> GetNewArrivalsAsync(int count = 10)
        {
            try
            {
                var products = await _productRepo.GetNewArrivalsAsync(count);
                var productDtos = products.Select(MapToProductDto).ToList();
                
                return (true, "New arrivals retrieved successfully", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting new arrivals: {ex.Message}");
                return (false, "An error occurred", new List<ProductDto>());
            }
        }

        public async Task<(bool success, string message, ProductDto? data)> CreateProductAsync(CreateProductDto dto)
        {
            try
            {
                // Check if product name already exists
                if (await _productRepo.ProductExistsAsync(dto.Name))
                {
                    return (false, "Product name already exists", null);
                }

                // Calculate discount if OldPrice is provided
                if (dto.OldPrice.HasValue && dto.OldPrice.Value > dto.Price)
                {
                    dto.DiscountPercentage = (int)Math.Round(((dto.OldPrice.Value - dto.Price) / dto.OldPrice.Value) * 100);
                }

                var product = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    OldPrice = dto.OldPrice,
                    DiscountPercentage = dto.DiscountPercentage,
                    Stock = dto.Stock,
                    CategoryId = dto.CategoryId,
                    IsFeatured = dto.IsFeatured,
                    IsBestSeller = dto.IsBestSeller,
                    IsFlashSale = dto.IsFlashSale,
                    IsNewArrival = dto.IsNewArrival
                };

                var createdProduct = await _productRepo.CreateProductAsync(product);

                // Add features if provided
                if (dto.Features.Any())
                {
                    var features = dto.Features.Select(f => new ProductFeature
                    {
                        ProductId = createdProduct.Id,
                        FeatureName = f.FeatureName,
                        FeatureValue = f.FeatureValue,
                        DisplayOrder = f.DisplayOrder
                    }).ToList();

                    await _productRepo.AddProductFeaturesAsync(features);
                }

                var productDto = MapToProductDto(await _productRepo.GetProductByIdAsync(createdProduct.Id));
                return (true, "Product created successfully", productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating product: {ex.Message}");
                return (false, "An error occurred while creating product", null);
            }
        }

        public async Task<(bool success, string message)> UpdateProductAsync(UpdateProductDto dto)
        {
            try
            {
                var product = await _productRepo.GetProductByIdAsync(dto.Id);
                
                if (product == null)
                {
                    return (false, "Product not found");
                }

                // Calculate discount
                if (dto.OldPrice.HasValue && dto.OldPrice.Value > dto.Price)
                {
                    dto.DiscountPercentage = (int)Math.Round(((dto.OldPrice.Value - dto.Price) / dto.OldPrice.Value) * 100);
                }

                product.Name = dto.Name;
                product.Description = dto.Description;
                product.Price = dto.Price;
                product.OldPrice = dto.OldPrice;
                product.DiscountPercentage = dto.DiscountPercentage;
                product.Stock = dto.Stock;
                product.CategoryId = dto.CategoryId;
                product.IsFeatured = dto.IsFeatured;
                product.IsBestSeller = dto.IsBestSeller;
                product.IsFlashSale = dto.IsFlashSale;
                product.IsNewArrival = dto.IsNewArrival;
                product.IsActive = dto.IsActive;

                await _productRepo.UpdateProductAsync(product);

                // Update features
                await _productRepo.DeleteProductFeaturesAsync(dto.Id);
                
                if (dto.Features.Any())
                {
                    var features = dto.Features.Select(f => new ProductFeature
                    {
                        ProductId = dto.Id,
                        FeatureName = f.FeatureName,
                        FeatureValue = f.FeatureValue,
                        DisplayOrder = f.DisplayOrder
                    }).ToList();

                    await _productRepo.AddProductFeaturesAsync(features);
                }

                return (true, "Product updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating product: {ex.Message}");
                return (false, "An error occurred while updating product");
            }
        }

        public async Task<(bool success, string message)> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _productRepo.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    return (false, "Product not found");
                }

                // Delete images from Cloudinary if needed
                // foreach (var image in product.ProductImages)
                // {
                //     await _cloudinaryService.DeleteImageAsync(image.CloudinaryPublicId);
                // }

                await _productRepo.DeleteProductAsync(id);
                
                return (true, "Product deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting product: {ex.Message}");
                return (false, "An error occurred while deleting product");
            }
        }

       public async Task<(bool success, string message)> UploadProductImageAsync(int productId, IFormFile file, bool isPrimary = false)
{
    try
    {
        var product = await _productRepo.GetProductByIdAsync(productId);
        
        if (product == null)
        {
            return (false, "Product not found");
        }

        // Validate file
        if (file == null || file.Length == 0)
        {
            return (false, "No file provided");
        }

        // Upload to Cloudinary
        var uploadResult = await _cloudinaryService.UploadImageAsync(file, "products");
        
        if (string.IsNullOrEmpty(uploadResult.Url))
        {
            return (false, "Failed to upload image to cloud storage");
        }

        // If this is primary, remove primary flag from other images
        if (isPrimary && product.ProductImages.Any())
        {
            foreach (var img in product.ProductImages.Where(i => i.IsPrimary))
            {
                img.IsPrimary = false;
            }
            await _productRepo.UpdateProductAsync(product);
        }

        var productImage = new ProductImage
        {
            ProductId = productId,
            ImageUrl = uploadResult.Url, // ✅ Cloudinary URL
            CloudinaryPublicId = uploadResult.PublicId, // ✅ Public ID for deletion
            IsPrimary = isPrimary,
            DisplayOrder = product.ProductImages.Count + 1,
            UploadedAt = DateTime.UtcNow
        };

        await _productRepo.AddProductImageAsync(productImage);

        // Update main product image if primary
        if (isPrimary)
        {
            product.ImageUrl = uploadResult.Url;
            await _productRepo.UpdateProductAsync(product);
        }

        _logger.LogInformation($"✅ Image uploaded successfully for product {productId}: {uploadResult.Url}");
        return (true, "Image uploaded successfully");
    }
    catch (Exception ex)
    {
        _logger.LogError($"❌ Error uploading image: {ex.Message}");
        return (false, $"An error occurred while uploading image: {ex.Message}");
    }
}

     public async Task<(bool success, string message)> DeleteProductImageAsync(int imageId)
{
    try
    {
        var image = await _productRepo.GetProductImageByIdAsync(imageId);
        
        if (image == null)
        {
            return (false, "Image not found");
        }

        // Delete from Cloudinary if PublicId exists
        if (!string.IsNullOrEmpty(image.CloudinaryPublicId))
        {
            var deleted = await _cloudinaryService.DeleteImageAsync(image.CloudinaryPublicId);
            
            if (!deleted)
            {
                _logger.LogWarning($"⚠️ Failed to delete image from Cloudinary: {image.CloudinaryPublicId}");
            }
        }

        // Delete from database
        await _productRepo.DeleteProductImageAsync(imageId);
        
        _logger.LogInformation($"✅ Image deleted successfully: {imageId}");
        return (true, "Image deleted successfully");
    }
    catch (Exception ex)
    {
        _logger.LogError($"❌ Error deleting image: {ex.Message}");
        return (false, "An error occurred while deleting image");
    }
}


        // ==================== Categories ====================
        public async Task<(bool success, string message, CategoryDto? data)> GetCategoryByIdAsync(int id)
        {
            try
            {
                var category = await _productRepo.GetCategoryByIdAsync(id);
                
                if (category == null)
                {
                    return (false, "Category not found", null);
                }

                var categoryDto = MapToCategoryDto(category);
                return (true, "Category retrieved successfully", categoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting category: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message, List<CategoryDto> data)> GetAllCategoriesAsync()
        {
            try
            {
                var categories = await _productRepo.GetAllCategoriesAsync();
                var categoryDtos = categories.Select(MapToCategoryDto).ToList();
                
                return (true, "Categories retrieved successfully", categoryDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting categories: {ex.Message}");
                return (false, "An error occurred", new List<CategoryDto>());
            }
        }

        public async Task<(bool success, string message, CategoryDto? data)> CreateCategoryAsync(CreateCategoryDto dto)
        {
            try
            {
                if (await _productRepo.CategoryExistsAsync(dto.Name))
                {
                    return (false, "Category name already exists", null);
                }

                var category = new Category
                {
                    Name = dto.Name,
                    IconClass = dto.IconClass,
                    Description = dto.Description
                };

                var createdCategory = await _productRepo.CreateCategoryAsync(category);
                var categoryDto = MapToCategoryDto(createdCategory);
                
                return (true, "Category created successfully", categoryDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating category: {ex.Message}");
                return (false, "An error occurred while creating category", null);
            }
        }

        public async Task<(bool success, string message)> UpdateCategoryAsync(UpdateCategoryDto dto)
        {
            try
            {
                var category = await _productRepo.GetCategoryByIdAsync(dto.Id);
                
                if (category == null)
                {
                    return (false, "Category not found");
                }

                category.Name = dto.Name;
                category.IconClass = dto.IconClass;
                category.Description = dto.Description;
                category.IsActive = dto.IsActive;

                await _productRepo.UpdateCategoryAsync(category);
                
                return (true, "Category updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating category: {ex.Message}");
                return (false, "An error occurred while updating category");
            }
        }

        public async Task<(bool success, string message)> DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _productRepo.GetCategoryByIdAsync(id);
                
                if (category == null)
                {
                    return (false, "Category not found");
                }

                if (category.Products.Any())
                {
                    return (false, "Cannot delete category with existing products");
                }

                await _productRepo.DeleteCategoryAsync(id);
                
                return (true, "Category deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting category: {ex.Message}");
                return (false, "An error occurred while deleting category");
            }
        }

        // ==================== Helper Methods ====================
        private ProductDto MapToProductDto(Product? product)
        {
            if (product == null) return null!;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                OldPrice = product.OldPrice,
                DiscountPercentage = product.DiscountPercentage,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                Rating = product.Rating,
                ReviewsCount = product.ReviewsCount,
                IsFeatured = product.IsFeatured,
                IsBestSeller = product.IsBestSeller,
                IsFlashSale = product.IsFlashSale,
                IsNewArrival = product.IsNewArrival,
                IsActive = product.IsActive,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? "",
                Images = product.ProductImages.Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary,
                    DisplayOrder = i.DisplayOrder
                }).ToList(),
                Features = product.ProductFeatures.Select(f => new ProductFeatureDto
                {
                    Id = f.Id,
                    FeatureName = f.FeatureName,
                    FeatureValue = f.FeatureValue,
                    DisplayOrder = f.DisplayOrder
                }).ToList()
            };
        }

        private CategoryDto MapToCategoryDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                IconClass = category.IconClass,
                Description = category.Description,
                IsActive = category.IsActive,
                ProductsCount = category.Products?.Count ?? 0
            };
        }
        
// Add these implementations to ProductService
public async Task<(bool success, string message)> SetImageAsPrimaryAsync(int imageId)
{
    try
    {
        var image = await _productRepo.GetProductImageByIdAsync(imageId);
        
        if (image == null)
        {
            return (false, "Image not found");
        }

        var product = await _productRepo.GetProductByIdAsync(image.ProductId);
        
        if (product == null)
        {
            return (false, "Product not found");
        }

        // Remove primary flag from all other images
        foreach (var img in product.ProductImages.Where(i => i.IsPrimary && i.Id != imageId))
        {
            img.IsPrimary = false;
        }

        // Set this image as primary
        image.IsPrimary = true;
        product.ImageUrl = image.ImageUrl;
        product.CloudinaryPublicId = image.CloudinaryPublicId;

        await _productRepo.UpdateProductAsync(product);

        _logger.LogInformation($"✅ Image {imageId} set as primary for product {product.Id}");
        return (true, "Image set as primary successfully");
    }
    catch (Exception ex)
    {
        _logger.LogError($"❌ Error setting image as primary: {ex.Message}");
        return (false, "An error occurred while setting image as primary");
    }
}

public async Task<(bool success, string message, List<ProductImageDto> data)> GetProductImagesAsync(int productId)
{
    try
    {
        var images = await _productRepo.GetProductImagesAsync(productId);
        
        var imageDtos = images.Select(i => new ProductImageDto
        {
            Id = i.Id,
            ImageUrl = i.ImageUrl,
            IsPrimary = i.IsPrimary,
            DisplayOrder = i.DisplayOrder
        }).ToList();

        return (true, "Images retrieved successfully", imageDtos);
    }
    catch (Exception ex)
    {
        _logger.LogError($"❌ Error getting product images: {ex.Message}");
        return (false, "An error occurred while retrieving images", new List<ProductImageDto>());
    }
}
    }
}