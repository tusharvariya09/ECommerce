using ECommerce.BLL.DTOs;

namespace ECommerce.BLL.Interfaces
{
    public interface IUserService
    {
        Task<PagedResult<UserListDto>> GetUsersAsync(int page, int pageSize, string? search = null, string? role = null);
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<UserDto> UpdateUserAsync(int id, UpdateProfileDto dto);
        Task DeleteUserAsync(int id);
        Task ToggleUserStatusAsync(int id);
        Task UpdateUserRoleAsync(int id, string role);
    }
}