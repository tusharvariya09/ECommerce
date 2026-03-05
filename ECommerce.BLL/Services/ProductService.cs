using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using ECommerce.DAL.Repositories;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepo;
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IGenericRepository<ProductReview> _reviewRepo;

        public ProductService(IProductRepository productRepo, IGenericRepository<Category> categoryRepo, IGenericRepository<ProductReview> reviewRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _reviewRepo = reviewRepo;
        }

        public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductFilterDto filter)
        {
            var (products, total) = await _productRepo.GetProductsPagedAsync(
                filter.Page, filter.PageSize, filter.Search, filter.CategoryId,
                filter.MinPrice, filter.MaxPrice, filter.SortBy, filter.IsActive, filter.IsFeatured);
            var dtos = products.Select(MapToDto);
            return new PagedResult<ProductDto>(dtos, total, filter.Page, filter.PageSize, (int)Math.Ceiling(total / (double)filter.PageSize));
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepo.GetProductWithDetailsAsync(id);
            return product == null ? null : MapToDtoWithReviews(product);
        }

        public async Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count = 8)
        {
            var products = await _productRepo.GetFeaturedProductsAsync(count);
            return products.Select(MapToDto);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
        {
            if (!await _productRepo.IsSkuUniqueAsync(dto.SKU))
                throw new InvalidOperationException($"SKU \"{dto.SKU}\" is already in use.");
            var product = new Product
            {
                Name = dto.Name, Description = dto.Description, Price = dto.Price,
                DiscountedPrice = dto.DiscountedPrice, StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl, ImageUrl2 = dto.ImageUrl2, ImageUrl3 = dto.ImageUrl3,
                SKU = dto.SKU, IsActive = dto.IsActive, IsFeatured = dto.IsFeatured,
                Brand = dto.Brand, Tags = dto.Tags, Weight = dto.Weight, Dimensions = dto.Dimensions,
                CategoryId = dto.CategoryId
            };
            await _productRepo.AddAsync(product);
            return (await GetProductByIdAsync(product.Id))!;
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto)
        {
            var product = await _productRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Product not found.");
            if (!await _productRepo.IsSkuUniqueAsync(dto.SKU, id))
                throw new InvalidOperationException($"SKU \"{dto.SKU}\" is already in use.");
            product.Name = dto.Name; product.Description = dto.Description; product.Price = dto.Price;
            product.DiscountedPrice = dto.DiscountedPrice; product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl; product.ImageUrl2 = dto.ImageUrl2; product.ImageUrl3 = dto.ImageUrl3;
            product.SKU = dto.SKU; product.IsActive = dto.IsActive; product.IsFeatured = dto.IsFeatured;
            product.Brand = dto.Brand; product.Tags = dto.Tags; product.Weight = dto.Weight;
            product.Dimensions = dto.Dimensions; product.CategoryId = dto.CategoryId;
            await _productRepo.UpdateAsync(product);
            return (await GetProductByIdAsync(id))!;
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Product not found.");
            await _productRepo.SoftDeleteAsync(product);
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            var cats = await _categoryRepo.Query()
                .Include(c => c.Products).Where(c => !c.IsDeleted).ToListAsync();
            return cats.Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.ImageUrl, c.Slug, c.IsActive, c.Products.Count(p => !p.IsDeleted)));
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var cat = new Category { Name = dto.Name, Description = dto.Description, ImageUrl = dto.ImageUrl, Slug = dto.Slug, ParentCategoryId = dto.ParentCategoryId };
            await _categoryRepo.AddAsync(cat);
            return new CategoryDto(cat.Id, cat.Name, cat.Description, cat.ImageUrl, cat.Slug, cat.IsActive, 0);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var cat = await _categoryRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Category not found.");
            cat.Name = dto.Name; cat.Description = dto.Description; cat.ImageUrl = dto.ImageUrl;
            cat.Slug = dto.Slug; cat.IsActive = dto.IsActive; cat.ParentCategoryId = dto.ParentCategoryId;
            await _categoryRepo.UpdateAsync(cat);
            return new CategoryDto(cat.Id, cat.Name, cat.Description, cat.ImageUrl, cat.Slug, cat.IsActive, 0);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var cat = await _categoryRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Category not found.");
            await _categoryRepo.SoftDeleteAsync(cat);
        }

        public async Task<ProductDto> AddReviewAsync(int userId, CreateReviewDto dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.ProductId)
                ?? throw new KeyNotFoundException("Product not found.");
            var existing = await _reviewRepo.FindFirstAsync(r => r.UserId == userId && r.ProductId == dto.ProductId);
            if (existing != null) throw new InvalidOperationException("You have already reviewed this product.");
            await _reviewRepo.AddAsync(new ProductReview { ProductId = dto.ProductId, UserId = userId, Rating = dto.Rating, Title = dto.Title, Comment = dto.Comment });
            var reviews = await _reviewRepo.FindAsync(r => r.ProductId == dto.ProductId && r.IsApproved);
            product.ReviewCount = reviews.Count();
            product.AverageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;
            await _productRepo.UpdateAsync(product);
            return (await GetProductByIdAsync(dto.ProductId))!;
        }

        private static ProductDto MapToDto(Product p) => new(
            p.Id, p.Name, p.Description, p.Price, p.DiscountedPrice, p.StockQuantity,
            p.ImageUrl, p.ImageUrl2, p.ImageUrl3, p.SKU, p.IsActive, p.IsFeatured,
            p.AverageRating, p.ReviewCount, p.Brand, p.Tags,
            p.CategoryId, p.Category?.Name ?? "", p.CreatedAt);

        private static ProductDto MapToDtoWithReviews(Product p) => new(
            p.Id, p.Name, p.Description, p.Price, p.DiscountedPrice, p.StockQuantity,
            p.ImageUrl, p.ImageUrl2, p.ImageUrl3, p.SKU, p.IsActive, p.IsFeatured,
            p.AverageRating, p.ReviewCount, p.Brand, p.Tags,
            p.CategoryId, p.Category?.Name ?? "", p.CreatedAt,
            p.Reviews?.Where(r => r.IsApproved).Select(r => new ProductReviewDto(r.Id, r.UserId,
                $"{r.User?.FirstName} {r.User?.LastName}".Trim(), r.Rating, r.Title, r.Comment, r.IsVerifiedPurchase, r.CreatedAt)));
    }
}