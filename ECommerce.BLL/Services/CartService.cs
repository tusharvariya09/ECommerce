using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using ECommerce.DAL.Repositories;

namespace ECommerce.BLL.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
        }

        public async Task<CartDto> GetCartAsync(int userId)
        {
            var items = await _cartRepo.GetUserCartAsync(userId);
            return BuildCartDto(items);
        }

        public async Task<CartDto> AddToCartAsync(int userId, AddToCartDto dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.ProductId)
                ?? throw new KeyNotFoundException("Product not found.");
            if (!product.IsActive) throw new InvalidOperationException("Product is not available.");
            if (product.StockQuantity < dto.Quantity) throw new InvalidOperationException("Insufficient stock.");

            var existing = await _cartRepo.GetCartItemAsync(userId, dto.ProductId);
            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
                if (existing.Quantity > product.StockQuantity) throw new InvalidOperationException("Insufficient stock.");
                await _cartRepo.UpdateAsync(existing);
            }
            else
            {
                await _cartRepo.AddAsync(new Domain.Entities.CartItem { UserId = userId, ProductId = dto.ProductId, Quantity = dto.Quantity });
            }
            return await GetCartAsync(userId);
        }

        public async Task<CartDto> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto)
        {
            var item = await _cartRepo.GetByIdAsync(cartItemId)
                ?? throw new KeyNotFoundException("Cart item not found.");
            if (item.UserId != userId) throw new UnauthorizedAccessException();
            var product = await _productRepo.GetByIdAsync(item.ProductId);
            if (product == null || product.StockQuantity < dto.Quantity) throw new InvalidOperationException("Insufficient stock.");
            item.Quantity = dto.Quantity;
            await _cartRepo.UpdateAsync(item);
            return await GetCartAsync(userId);
        }

        public async Task<CartDto> RemoveFromCartAsync(int userId, int cartItemId)
        {
            var item = await _cartRepo.GetByIdAsync(cartItemId)
                ?? throw new KeyNotFoundException("Cart item not found.");
            if (item.UserId != userId) throw new UnauthorizedAccessException();
            await _cartRepo.DeleteAsync(item);
            return await GetCartAsync(userId);
        }

        public async Task ClearCartAsync(int userId) => await _cartRepo.ClearCartAsync(userId);

        public async Task<int> GetCartItemCountAsync(int userId) => await _cartRepo.GetCartItemCountAsync(userId);

        private static CartDto BuildCartDto(IEnumerable<Domain.Entities.CartItem> items)
        {
            var dtos = items.Select(ci => {
                var price = ci.Product.DiscountedPrice ?? ci.Product.Price;
                return new CartItemDto(ci.Id, ci.ProductId, ci.Product.Name, ci.Product.ImageUrl,
                    ci.Product.Price, ci.Product.DiscountedPrice, ci.Quantity, price * ci.Quantity, ci.Product.StockQuantity);
            }).ToList();
            return new CartDto(dtos, dtos.Sum(d => d.LineTotal), dtos.Sum(d => d.Quantity));
        }
    }
}