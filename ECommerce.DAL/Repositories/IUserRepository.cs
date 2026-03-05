using ECommerce.Domain.Entities;

namespace ECommerce.DAL.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<(IEnumerable<User> Users, int TotalCount)> GetUsersPagedAsync(int page, int pageSize, string? search = null, string? role = null);
        Task<bool> IsEmailTakenAsync(string email, int? excludeId = null);
    }
}
