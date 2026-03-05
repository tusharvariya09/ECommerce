using ECommerce.DAL.Context;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DAL.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<Product> Products, int TotalCount)> GetProductsPagedAsync(
            int page, int pageSize, string? search = null, int? categoryId = null,
            decimal? minPrice = null, decimal? maxPrice = null, string? sortBy = null,
            bool? isActive = null, bool? isFeatured = null)
        {
            var query = _dbSet
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search) || p.Brand!.Contains(search));
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);
            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice);
            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);
            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive);
            if (isFeatured.HasValue)
                query = query.Where(p => p.IsFeatured == isFeatured);

            query = sortBy switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                "rating" => query.OrderByDescending(p => p.AverageRating),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalCount = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (products, totalCount);
        }

        public async Task<Product?> GetProductWithDetailsAsync(int id) =>
            await _dbSet.Include(p => p.Category)
                        .Include(p => p.Reviews).ThenInclude(r => r.User)
                        .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 8) =>
            await _dbSet.Include(p => p.Category)
                        .Where(p => p.IsFeatured && p.IsActive)
                        .OrderByDescending(p => p.CreatedAt)
                        .Take(count).ToListAsync();

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId) =>
            await _dbSet.Include(p => p.Category)
                        .Where(p => p.CategoryId == categoryId && p.IsActive)
                        .ToListAsync();

        public async Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null)
        {
            var query = _dbSet.Where(p => p.SKU == sku);
            if (excludeId.HasValue) query = query.Where(p => p.Id != excludeId);
            return !await query.AnyAsync();
        }

        public async Task UpdateStockAsync(int productId, int quantityChange)
        {
            var product = await _dbSet.FindAsync(productId);
            if (product != null)
            {
                product.StockQuantity += quantityChange;
                product.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
    }
}
