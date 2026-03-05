using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) => _orderService = orderService;

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdmin => User.IsInRole("Admin");

        /// <summary>Create order from cart</summary>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            try { return Created("", await _orderService.CreateOrderAsync(UserId, dto)); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        /// <summary>Get current user orders</summary>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders() =>
            Ok(await _orderService.GetUserOrdersAsync(UserId));

        /// <summary>Get order by ID</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var userId = IsAdmin ? (int?)null : UserId;
            var order = await _orderService.GetOrderByIdAsync(id, userId);
            return order == null ? NotFound() : Ok(order);
        }

        /// <summary>Get all orders (Admin only)</summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] OrderStatus? status = null,
            [FromQuery] string? search = null) =>
            Ok(await _orderService.GetAllOrdersAsync(page, pageSize, null, status, search));

        /// <summary>Update order status (Admin only)</summary>
        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            try { return Ok(await _orderService.UpdateOrderStatusAsync(id, dto)); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Get dashboard stats (Admin only)</summary>
        [HttpGet("dashboard")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDashboard() =>
            Ok(await _orderService.GetDashboardStatsAsync());
    }
}