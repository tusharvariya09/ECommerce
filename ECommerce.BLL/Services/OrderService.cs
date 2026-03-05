using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using ECommerce.DAL.Repositories;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;
        private readonly IGenericRepository<Coupon> _couponRepo;

        public OrderService(IOrderRepository orderRepo, ICartRepository cartRepo, IProductRepository productRepo, IGenericRepository<Coupon> couponRepo)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _couponRepo = couponRepo;
        }

        public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto)
        {
            var cartItems = (await _cartRepo.GetUserCartAsync(userId)).ToList();
            if (!cartItems.Any()) throw new InvalidOperationException("Cart is empty.");

            decimal subTotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var ci in cartItems)
            {
                var product = await _productRepo.GetByIdAsync(ci.ProductId)
                    ?? throw new InvalidOperationException($"Product {ci.ProductId} not found.");
                if (product.StockQuantity < ci.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for {product.Name}.");
                var unitPrice = product.DiscountedPrice ?? product.Price;
                subTotal += unitPrice * ci.Quantity;
                orderItems.Add(new OrderItem
                {
                    ProductId = ci.ProductId, ProductName = product.Name, ProductImage = product.ImageUrl,
                    Quantity = ci.Quantity, UnitPrice = unitPrice, TotalPrice = unitPrice * ci.Quantity
                });
                await _productRepo.UpdateStockAsync(ci.ProductId, -ci.Quantity);
            }

            decimal discount = 0;
            string? couponCode = null;
            if (!string.IsNullOrEmpty(dto.CouponCode))
            {
                var coupon = await _couponRepo.FindFirstAsync(c => c.Code == dto.CouponCode && c.IsActive && (!c.ExpiresAt.HasValue || c.ExpiresAt > DateTime.UtcNow));
                if (coupon != null && (!coupon.MinimumOrderAmount.HasValue || subTotal >= coupon.MinimumOrderAmount))
                {
                    discount = coupon.DiscountType == DiscountType.Percentage
                        ? subTotal * (coupon.DiscountValue / 100)
                        : coupon.DiscountValue;
                    if (coupon.MaximumDiscountAmount.HasValue) discount = Math.Min(discount, coupon.MaximumDiscountAmount.Value);
                    coupon.UsageCount++;
                    await _couponRepo.UpdateAsync(coupon);
                    couponCode = dto.CouponCode;
                }
            }

            var shipping = subTotal > 100 ? 0 : 9.99m;
            var tax = (subTotal - discount) * 0.08m;
            var total = subTotal - discount + shipping + tax;

            var order = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                UserId = userId,
                SubTotal = subTotal, ShippingCost = shipping, TaxAmount = tax, TotalAmount = total,
                DiscountAmount = discount > 0 ? discount : null, CouponCode = couponCode,
                ShippingAddress = dto.ShippingAddress, ShippingCity = dto.ShippingCity,
                ShippingCountry = dto.ShippingCountry, ShippingPostalCode = dto.ShippingPostalCode,
                PaymentMethod = dto.PaymentMethod, Notes = dto.Notes,
                OrderItems = orderItems
            };

            await _orderRepo.AddAsync(order);
            await _cartRepo.ClearCartAsync(userId);

            return (await GetOrderByIdAsync(order.Id))!;
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int id, int? userId = null)
        {
            var order = await _orderRepo.GetOrderWithDetailsAsync(id);
            if (order == null) return null;
            if (userId.HasValue && order.UserId != userId) return null;
            return MapToDto(order);
        }

        public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _orderRepo.GetUserOrdersAsync(userId);
            return orders.Select(MapToDto);
        }

        public async Task<PagedResult<OrderDto>> GetAllOrdersAsync(int page, int pageSize, int? userId = null, OrderStatus? status = null, string? search = null)
        {
            var (orders, total) = await _orderRepo.GetOrdersPagedAsync(page, pageSize, userId, status, search);
            var dtos = orders.Select(MapToDto);
            return new PagedResult<OrderDto>(dtos, total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
        {
            var order = await _orderRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Order not found.");
            order.Status = dto.Status;
            if (dto.TrackingNumber != null) order.TrackingNumber = dto.TrackingNumber;
            if (dto.Notes != null) order.Notes = dto.Notes;
            if (dto.Status == OrderStatus.Shipped) order.ShippedAt = DateTime.UtcNow;
            if (dto.Status == OrderStatus.Delivered) { order.DeliveredAt = DateTime.UtcNow; order.PaymentStatus = PaymentStatus.Paid; order.PaidAt = DateTime.UtcNow; }
            await _orderRepo.UpdateAsync(order);
            return (await GetOrderByIdAsync(id))!;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalOrders = await _orderRepo.CountAsync();
            var pending = await _orderRepo.GetOrderCountByStatusAsync(OrderStatus.Pending);
            var totalProducts = await _productRepo.CountAsync();
            var revenue = await _orderRepo.GetTotalRevenueAsync();
            var monthRevenue = await _orderRepo.GetTotalRevenueAsync(new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1));
            var recentOrders = (await _orderRepo.GetOrdersPagedAsync(1, 5)).Orders.Select(o => new RecentOrderDto(o.Id, o.OrderNumber, $"{o.User?.FirstName} {o.User?.LastName}", o.TotalAmount, o.Status.ToString(), o.CreatedAt));
            var topProducts = await _productRepo.Query()
                .Include(p => p.OrderItems)
                .OrderByDescending(p => p.OrderItems.Sum(oi => oi.Quantity))
                .Take(5)
                .Select(p => new TopProductDto(p.Id, p.Name, p.OrderItems.Sum(oi => oi.Quantity), p.OrderItems.Sum(oi => oi.TotalPrice)))
                .ToListAsync();
            return new DashboardStatsDto(totalOrders, pending, totalProducts, 0, revenue, monthRevenue, recentOrders, topProducts);
        }

        private static OrderDto MapToDto(Order o) => new(
            o.Id, o.OrderNumber, o.UserId, o.User?.Email ?? "", $"{o.User?.FirstName} {o.User?.LastName}".Trim(),
            o.Status, o.Status.ToString(), o.SubTotal, o.ShippingCost, o.TaxAmount, o.TotalAmount,
            o.DiscountAmount, o.CouponCode, o.ShippingAddress, o.ShippingCity, o.ShippingCountry, o.ShippingPostalCode,
            o.TrackingNumber, o.PaymentStatus, o.PaymentMethod, o.CreatedAt, o.PaidAt, o.ShippedAt, o.DeliveredAt, o.Notes,
            o.OrderItems?.Select(oi => new OrderItemDto(oi.Id, oi.ProductId, oi.ProductName, oi.ProductImage, oi.Quantity, oi.UnitPrice, oi.TotalPrice)) ?? []);
    }
}