using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<UserDto?> LoginAsync(LoginDto loginDto);
        Task<bool> RegisterAsync(RegisterDto registerDto);
        Task<bool> CreateUserAsync(RegisterDto registerDto, Guid? institutionId);
        Task LogoutAsync();
    }
}
