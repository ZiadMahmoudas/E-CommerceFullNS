// API/Controllers/ProductsController.cs
using API.DTOS.products;
using API.services.interfaceService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;
        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("images/{imageId}/set-primary")]
        public async Task<IActionResult> SetImageAsPrimary(int imageId)
        {
            var result = await _productService.SetImageAsPrimaryAsync(imageId);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }

        // ✅ NEW: Get all images for a product
        [HttpGet("{id}/images")]
        public async Task<IActionResult> GetProductImages(int id)
        {
            var result = await _productService.GetProductImagesAsync(id);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { images = result.data });
        }
        // ==================== Public Endpoints ====================

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _productService.GetAllProductsAsync();

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { products = result.data });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);

            if (!result.success)
            {
                return NotFound(new { message = result.message });
            }

            return Ok(new { product = result.data });
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilteredProducts([FromBody] ProductFilterDto filter)
        {
            var result = await _productService.GetFilteredProductsAsync(filter);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { products = result.data, count = result.data.Count });
        }

        [HttpGet("best-sellers")]
        public async Task<IActionResult> GetBestSellers([FromQuery] int count = 10)
        {
            var result = await _productService.GetBestSellersAsync(count);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { products = result.data });
        }

        [HttpGet("flash-sales")]
        public async Task<IActionResult> GetFlashSales([FromQuery] int count = 10)
        {
            var result = await _productService.GetFlashSalesAsync(count);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { products = result.data });
        }

        [HttpGet("featured")]
        public async Task<IActionResult> GetFeaturedProducts([FromQuery] int count = 10)
        {
            var result = await _productService.GetFeaturedProductsAsync(count);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { products = result.data });
        }

        [HttpGet("new-arrivals")]
        public async Task<IActionResult> GetNewArrivals([FromQuery] int count = 10)
        {
            var result = await _productService.GetNewArrivalsAsync(count);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { products = result.data });
        }

        // ==================== Admin Endpoints ====================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _productService.CreateProductAsync(dto);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return CreatedAtAction(nameof(GetProductById), new { id = result.data!.Id }, new { product = result.data });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _productService.UpdateProductAsync(dto);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProductAsync(id);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/images/batch")]
        public async Task<IActionResult> UploadMultipleProductImages(
                  int id,
                  [FromForm] List<IFormFile> files,
                  [FromQuery] int primaryIndex = 0)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new { message = "No files uploaded" });
            }

            if (files.Count > 10)
            {
                return BadRequest(new { message = "Maximum 10 images allowed per upload" });
            }

            _logger.LogInformation($"📤 Uploading {files.Count} images for product {id}");

            var uploadedCount = 0;
            var failedCount = 0;
            var uploadedUrls = new List<string>();

            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var isPrimary = (i == primaryIndex && primaryIndex >= 0);

                var result = await _productService.UploadProductImageAsync(id, file, isPrimary);

                if (result.success)
                {
                    uploadedCount++;
                    _logger.LogInformation($"✅ Image {i + 1}/{files.Count} uploaded successfully");
                }
                else
                {
                    failedCount++;
                    _logger.LogError($"❌ Image {i + 1}/{files.Count} failed: {result.message}");
                }
            }

            if (failedCount == 0)
            {
                return Ok(new
                {
                    message = $"All {uploadedCount} images uploaded successfully",
                    uploadedCount,
                    failedCount = 0
                });
            }
            else if (uploadedCount > 0)
            {
                return Ok(new
                {
                    message = $"{uploadedCount} images uploaded, {failedCount} failed",
                    uploadedCount,
                    failedCount
                });
            }
            else
            {
                return BadRequest(new
                {
                    message = "Failed to upload all images",
                    uploadedCount = 0,
                    failedCount
                });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/images")]
        public async Task<IActionResult> UploadProductImage(int id, IFormFile file, [FromQuery] bool isPrimary = false)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded" });
            }

            var result = await _productService.UploadProductImageAsync(id, file, isPrimary);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("images/{imageId}")]
        public async Task<IActionResult> DeleteProductImage(int imageId)
        {
            var result = await _productService.DeleteProductImageAsync(imageId);

            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }
    }
}


