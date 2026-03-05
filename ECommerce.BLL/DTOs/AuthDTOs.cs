namespace ECommerce.BLL.DTOs
{
    public record RegisterDto(string FirstName, string LastName, string Email, string Password, string? PhoneNumber = null);
    public record LoginDto(string Email, string Password);
    public record AuthResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserDto User);
    public record RefreshTokenDto(string RefreshToken);
    public record ChangePasswordDto(string CurrentPassword, string NewPassword);
}