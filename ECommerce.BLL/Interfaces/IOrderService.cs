using ECommerce.BLL.DTOs;
using ECommerce.Domain.Enums;

namespace ECommerce.BLL.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto);
        Task<OrderDto?> GetOrderByIdAsync(int id, int? userId = null);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId);
        Task<PagedResult<OrderDto>> GetAllOrdersAsync(int page, int pageSize, int? userId = null, OrderStatus? status = null, string? search = null);
        Task<OrderDto> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto);
        Task<DashboardStatsDto> GetDashboardStatsAsync();
    }
}