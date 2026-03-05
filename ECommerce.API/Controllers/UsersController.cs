using ECommerce.BLL.DTOs;
using ECommerce.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) => _userService = userService;

        /// <summary>Get paginated users list</summary>
        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null,
            [FromQuery] string? role = null) =>
            Ok(await _userService.GetUsersAsync(page, pageSize, search, role));

        /// <summary>Get user by ID</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        /// <summary>Update user</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateProfileDto dto)
        {
            try { return Ok(await _userService.UpdateUserAsync(id, dto)); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Delete user</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try { await _userService.DeleteUserAsync(id); return NoContent(); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Toggle user active status</summary>
        [HttpPatch("{id}/toggle-status")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try { await _userService.ToggleUserStatusAsync(id); return Ok(new { message = "Status updated." }); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        /// <summary>Update user role</summary>
        [HttpPatch("{id}/role")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] string role)
        {
            try { await _userService.UpdateUserRoleAsync(id, role); return Ok(new { message = "Role updated." }); }
            catch (KeyNotFoundException) { return NotFound(); }
        }
    }
}