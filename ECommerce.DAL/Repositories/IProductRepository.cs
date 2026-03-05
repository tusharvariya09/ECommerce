using ECommerce.Domain.Entities;

namespace ECommerce.DAL.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<(IEnumerable<Product> Products, int TotalCount)> GetProductsPagedAsync(
            int page, int pageSize, string? search = null, int? categoryId = null,
            decimal? minPrice = null, decimal? maxPrice = null, string? sortBy = null,
            bool? isActive = null, bool? isFeatured = null);
        Task<Product?> GetProductWithDetailsAsync(int id);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 8);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<bool> IsSkuUniqueAsync(string sku, int? excludeId = null);
        Task UpdateStockAsync(int productId, int quantityChange);
    }
}
