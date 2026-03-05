namespace ECommerce.BLL.DTOs
{
    public record UserDto(int Id, string FirstName, string LastName, string Email, string Role, string? PhoneNumber, string? Address, string? City, string? Country, bool IsActive, DateTime CreatedAt, DateTime? LastLoginAt);
    public record UpdateProfileDto(string FirstName, string LastName, string? PhoneNumber, string? Address, string? City, string? Country, string? PostalCode);
    public record UserListDto(int Id, string FullName, string Email, string Role, bool IsActive, DateTime CreatedAt);
    public record PagedResult<T>(IEnumerable<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);
}