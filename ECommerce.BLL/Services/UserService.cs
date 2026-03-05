using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using ECommerce.DAL.Repositories;

namespace ECommerce.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        public UserService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task<PagedResult<UserListDto>> GetUsersAsync(int page, int pageSize, string? search = null, string? role = null)
        {
            var (users, total) = await _userRepo.GetUsersPagedAsync(page, pageSize, search, role);
            var dtos = users.Select(u => new UserListDto(u.Id, $"{u.FirstName} {u.LastName}", u.Email, u.Role, u.IsActive, u.CreatedAt));
            return new PagedResult<UserListDto>(dtos, total, page, pageSize, (int)Math.Ceiling(total / (double)pageSize));
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var u = await _userRepo.GetByIdAsync(id);
            return u == null ? null : new UserDto(u.Id, u.FirstName, u.LastName, u.Email, u.Role, u.PhoneNumber, u.Address, u.City, u.Country, u.IsActive, u.CreatedAt, u.LastLoginAt);
        }

        public async Task<UserDto> UpdateUserAsync(int id, UpdateProfileDto dto)
        {
            var u = await _userRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("User not found.");
            u.FirstName = dto.FirstName; u.LastName = dto.LastName; u.PhoneNumber = dto.PhoneNumber;
            u.Address = dto.Address; u.City = dto.City; u.Country = dto.Country; u.PostalCode = dto.PostalCode;
            await _userRepo.UpdateAsync(u);
            return (await GetUserByIdAsync(id))!;
        }

        public async Task DeleteUserAsync(int id)
        {
            var u = await _userRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("User not found.");
            await _userRepo.SoftDeleteAsync(u);
        }

        public async Task ToggleUserStatusAsync(int id)
        {
            var u = await _userRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("User not found.");
            u.IsActive = !u.IsActive;
            await _userRepo.UpdateAsync(u);
        }

        public async Task UpdateUserRoleAsync(int id, string role)
        {
            var u = await _userRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException("User not found.");
            u.Role = role;
            await _userRepo.UpdateAsync(u);
        }
    }
}