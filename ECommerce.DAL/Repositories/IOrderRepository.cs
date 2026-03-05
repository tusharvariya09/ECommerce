using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;

namespace ECommerce.DAL.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetOrderWithDetailsAsync(int id);
        Task<(IEnumerable<Order> Orders, int TotalCount)> GetOrdersPagedAsync(
            int page, int pageSize, int? userId = null, OrderStatus? status = null, string? search = null);
        Task<IEnumerable<Order>> GetUserOrdersAsync(int userId);
        Task<Order?> GetOrderByNumberAsync(string orderNumber);
        Task<decimal> GetTotalRevenueAsync(DateTime? from = null, DateTime? to = null);
        Task<int> GetOrderCountByStatusAsync(OrderStatus status);
    }
}
