using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService) => _productService = productService;

        /// <summary>Get paginated products with filters</summary>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ProductFilterDto filter) =>
            Ok(await _productService.GetProductsAsync(filter));

        /// <summary>Get featured products</summary>
        [HttpGet("featured")]
        public async Task<IActionResult> GetFeatured([FromQuery] int count = 8) =>
            Ok(await _productService.GetFeaturedProductsAsync(count));

        /// <summary>Get product by ID with reviews</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            return product == null ? NotFound() : Ok(product);
        }

        /// <summary>Create a new product (Admin only)</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            try { return Created("", await _productService.CreateProductAsync(dto)); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }

        /// <summary>Update a product (Admin only)</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            try { return Ok(await _productService.UpdateProductAsync(id, dto)); }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }

        /// <summary>Delete a product (Admin only)</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try { await _productService.DeleteProductAsync(id); return NoContent(); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Get all categories</summary>
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories() =>
            Ok(await _productService.GetCategoriesAsync());

        /// <summary>Create category (Admin only)</summary>
        [HttpPost("categories")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto) =>
            Created("", await _productService.CreateCategoryAsync(dto));

        /// <summary>Update category (Admin only)</summary>
        [HttpPut("categories/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            try { return Ok(await _productService.UpdateCategoryAsync(id, dto)); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Delete category (Admin only)</summary>
        [HttpDelete("categories/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try { await _productService.DeleteCategoryAsync(id); return NoContent(); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Add a product review</summary>
        [HttpPost("{id}/reviews")]
        [Authorize]
        public async Task<IActionResult> AddReview(int id, [FromBody] CreateReviewDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                return Ok(await _productService.AddReviewAsync(userId, dto with { ProductId = id }));
            }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        }
    }
}