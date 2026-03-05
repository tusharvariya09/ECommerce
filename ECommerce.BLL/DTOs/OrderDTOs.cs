using ECommerce.Domain.Enums;

namespace ECommerce.BLL.DTOs
{
    public record OrderDto(int Id, string OrderNumber, int UserId, string UserEmail, string UserName, OrderStatus Status, string StatusLabel, decimal SubTotal, decimal ShippingCost, decimal TaxAmount, decimal TotalAmount, decimal? DiscountAmount, string? CouponCode, string ShippingAddress, string ShippingCity, string ShippingCountry, string ShippingPostalCode, string? TrackingNumber, PaymentStatus PaymentStatus, string? PaymentMethod, DateTime CreatedAt, DateTime? PaidAt, DateTime? ShippedAt, DateTime? DeliveredAt, string? Notes, IEnumerable<OrderItemDto> Items);
    public record OrderItemDto(int Id, int ProductId, string ProductName, string? ProductImage, int Quantity, decimal UnitPrice, decimal TotalPrice);
    public record CreateOrderDto(string ShippingAddress, string ShippingCity, string ShippingCountry, string ShippingPostalCode, string? PaymentMethod, string? CouponCode, string? Notes);
    public record UpdateOrderStatusDto(OrderStatus Status, string? TrackingNumber = null, string? Notes = null);
    public record OrderSummaryDto(int Id, string OrderNumber, OrderStatus Status, decimal TotalAmount, int ItemCount, DateTime CreatedAt);
    public record DashboardStatsDto(int TotalOrders, int PendingOrders, int TotalProducts, int TotalUsers, decimal TotalRevenue, decimal RevenueThisMonth, IEnumerable<RecentOrderDto> RecentOrders, IEnumerable<TopProductDto> TopProducts);
    public record RecentOrderDto(int Id, string OrderNumber, string CustomerName, decimal Total, string Status, DateTime Date);
    public record TopProductDto(int Id, string Name, int TotalSold, decimal Revenue);
}