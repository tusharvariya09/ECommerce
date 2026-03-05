namespace ECommerce.BLL.DTOs
{
    public record ProductDto(int Id, string Name, string Description, decimal Price, decimal? DiscountedPrice, int StockQuantity, string? ImageUrl, string? ImageUrl2, string? ImageUrl3, string SKU, bool IsActive, bool IsFeatured, double? AverageRating, int ReviewCount, string? Brand, string? Tags, int CategoryId, string CategoryName, DateTime CreatedAt, IEnumerable<ProductReviewDto>? Reviews = null);
    public record CreateProductDto(string Name, string Description, decimal Price, decimal? DiscountedPrice, int StockQuantity, string? ImageUrl, string? ImageUrl2, string? ImageUrl3, string SKU, bool IsActive, bool IsFeatured, string? Brand, string? Tags, decimal? Weight, string? Dimensions, int CategoryId);
    public record UpdateProductDto(string Name, string Description, decimal Price, decimal? DiscountedPrice, int StockQuantity, string? ImageUrl, string? ImageUrl2, string? ImageUrl3, string SKU, bool IsActive, bool IsFeatured, string? Brand, string? Tags, decimal? Weight, string? Dimensions, int CategoryId);
    public record ProductFilterDto(string? Search = null, int? CategoryId = null, decimal? MinPrice = null, decimal? MaxPrice = null, string? SortBy = null, bool? IsActive = null, bool? IsFeatured = null, int Page = 1, int PageSize = 12);
    public record ProductReviewDto(int Id, int UserId, string UserName, int Rating, string? Title, string? Comment, bool IsVerifiedPurchase, DateTime CreatedAt);
    public record CreateReviewDto(int ProductId, int Rating, string? Title, string? Comment);
    public record CategoryDto(int Id, string Name, string? Description, string? ImageUrl, string? Slug, bool IsActive, int ProductCount);
    public record CreateCategoryDto(string Name, string? Description, string? ImageUrl, string? Slug, int? ParentCategoryId);
    public record UpdateCategoryDto(string Name, string? Description, string? ImageUrl, string? Slug, bool IsActive, int? ParentCategoryId);
}