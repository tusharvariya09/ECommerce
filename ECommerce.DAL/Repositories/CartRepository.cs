using ECommerce.DAL.Context;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DAL.Repositories
{
    public class CartRepository : GenericRepository<CartItem>, ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<CartItem>> GetUserCartAsync(int userId) =>
            await _dbSet.Include(ci => ci.Product).ThenInclude(p => p.Category)
                        .Where(ci => ci.UserId == userId)
                        .ToListAsync();

        public async Task<CartItem?> GetCartItemAsync(int userId, int productId) =>
            await _dbSet.Include(ci => ci.Product)
                        .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

        public async Task ClearCartAsync(int userId)
        {
            var items = await _dbSet.Where(ci => ci.UserId == userId).ToListAsync();
            _dbSet.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCartItemCountAsync(int userId) =>
            await _dbSet.Where(ci => ci.UserId == userId).SumAsync(ci => ci.Quantity);
    }
}
