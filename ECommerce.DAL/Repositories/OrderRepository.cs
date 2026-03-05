using ECommerce.DAL.Context;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DAL.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        public async Task<Order?> GetOrderWithDetailsAsync(int id) =>
            await _dbSet.Include(o => o.User)
                        .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                        .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<(IEnumerable<Order> Orders, int TotalCount)> GetOrdersPagedAsync(
            int page, int pageSize, int? userId = null, OrderStatus? status = null, string? search = null)
        {
            var query = _dbSet.Include(o => o.User).Include(o => o.OrderItems).AsQueryable();
            if (userId.HasValue) query = query.Where(o => o.UserId == userId);
            if (status.HasValue) query = query.Where(o => o.Status == status);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(o => o.OrderNumber.Contains(search) || o.User.Email.Contains(search));
            var total = await query.CountAsync();
            var orders = await query.OrderByDescending(o => o.CreatedAt)
                                    .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (orders, total);
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(int userId) =>
            await _dbSet.Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                        .Where(o => o.UserId == userId)
                        .OrderByDescending(o => o.CreatedAt).ToListAsync();

        public async Task<Order?> GetOrderByNumberAsync(string orderNumber) =>
            await _dbSet.Include(o => o.User)
                        .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                        .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

        public async Task<decimal> GetTotalRevenueAsync(DateTime? from = null, DateTime? to = null)
        {
            var query = _dbSet.Where(o => o.PaymentStatus == PaymentStatus.Paid);
            if (from.HasValue) query = query.Where(o => o.CreatedAt >= from);
            if (to.HasValue) query = query.Where(o => o.CreatedAt <= to);
            return await query.SumAsync(o => o.TotalAmount);
        }

        public async Task<int> GetOrderCountByStatusAsync(OrderStatus status) =>
            await _dbSet.CountAsync(o => o.Status == status);
    }
}
