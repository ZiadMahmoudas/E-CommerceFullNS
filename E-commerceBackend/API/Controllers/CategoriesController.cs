// API/Controllers/CategoriesController.cs
using API.DTOS.products;
using API.services.interfaceService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly IProductService _productService;

        public CategoriesController(IProductService productService)
        {
            _productService = productService;
        }

        // ==================== Public Endpoints ====================
        
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _productService.GetAllCategoriesAsync();
            
            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { categories = result.data });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var result = await _productService.GetCategoryByIdAsync(id);
            
            if (!result.success)
            {
                return NotFound(new { message = result.message });
            }

            return Ok(new { category = result.data });
        }

        // ==================== Admin Endpoints ====================
        
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _productService.CreateCategoryAsync(dto);
            
            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return CreatedAtAction(nameof(GetCategoryById), new { id = result.data!.Id }, new { category = result.data });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _productService.UpdateCategoryAsync(dto);
            
            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _productService.DeleteCategoryAsync(id);
            
            if (!result.success)
            {
                return BadRequest(new { message = result.message });
            }

            return Ok(new { message = result.message });
        }
    }
}