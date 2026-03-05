using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService) => _cartService = cartService;

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        /// <summary>Get current user cart</summary>
        [HttpGet]
        public async Task<IActionResult> GetCart() => Ok(await _cartService.GetCartAsync(UserId));

        /// <summary>Add item to cart</summary>
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            try { return Ok(await _cartService.AddToCartAsync(UserId, dto)); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Update cart item quantity</summary>
        [HttpPut("{itemId}")]
        public async Task<IActionResult> UpdateItem(int itemId, [FromBody] UpdateCartItemDto dto)
        {
            try { return Ok(await _cartService.UpdateCartItemAsync(UserId, itemId, dto)); }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Remove item from cart</summary>
        [HttpDelete("{itemId}")]
        public async Task<IActionResult> RemoveItem(int itemId)
        {
            try { return Ok(await _cartService.RemoveFromCartAsync(UserId, itemId)); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Clear all items from cart</summary>
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(UserId);
            return Ok(new { message = "Cart cleared." });
        }

        /// <summary>Get cart item count</summary>
        [HttpGet("count")]
        public async Task<IActionResult> GetCount() =>
            Ok(new { count = await _cartService.GetCartItemCountAsync(UserId) });
    }
}