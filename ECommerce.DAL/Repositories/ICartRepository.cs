using ECommerce.Domain.Entities;

namespace ECommerce.DAL.Repositories
{
    public interface ICartRepository : IGenericRepository<CartItem>
    {
        Task<IEnumerable<CartItem>> GetUserCartAsync(int userId);
        Task<CartItem?> GetCartItemAsync(int userId, int productId);
        Task ClearCartAsync(int userId);
        Task<int> GetCartItemCountAsync(int userId);
    }
}
