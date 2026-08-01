using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using EduManager.Domain.Enums;
using System.Security.Cryptography;
using System.Text;

namespace EduManager.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByEmailAsync(loginDto.Email);
            if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash))
                return null;

            return new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Phone = user.Phone,
                Address = user.Address,
                InstitutionId = user.InstitutionId
            };
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            return await CreateUserAsync(registerDto, null);
        }

        public async Task<bool> CreateUserAsync(RegisterDto registerDto, Guid? institutionId)
        {
            var existingUser = await _userRepository.GetByEmailAsync(registerDto.Email);
            if (existingUser != null) return false;

            var user = new User
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                PasswordHash = HashPassword(registerDto.Password),
                Role = registerDto.Role,
                Phone = registerDto.Phone,
                Address = registerDto.Address,
                InstitutionId = institutionId
            };

            await _userRepository.AddAsync(user);

            if (user.Role == UserRole.Student)
            {
                var student = new Student { UserId = user.Id };
                var studentRepo = _userRepository as IStudentRepository;
                if (studentRepo != null) await studentRepo.AddAsync(student);
            }

            return true;
        }

        public Task LogoutAsync()
        {
            return Task.CompletedTask;
        }

        public static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }
    }
}
