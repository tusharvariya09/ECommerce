namespace ECommerce.BLL.DTOs
{
    public record CartDto(IEnumerable<CartItemDto> Items, decimal SubTotal, int TotalItems);
    public record CartItemDto(int Id, int ProductId, string ProductName, string? ProductImage, decimal UnitPrice, decimal? DiscountedPrice, int Quantity, decimal LineTotal, int AvailableStock);
    public record AddToCartDto(int ProductId, int Quantity);
    public record UpdateCartItemDto(int Quantity);
}