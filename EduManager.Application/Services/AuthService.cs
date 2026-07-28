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
                Address = user.Address
            };
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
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
                Address = registerDto.Address
            };

            await _userRepository.AddAsync(user);

            if (user.Role == UserRole.Student)
            {
                var student = new Student { UserId = user.Id };
                var studentRepo = _userRepository as IStudentRepository;
                if (studentRepo != null) await studentRepo.AddAsync(student);
            }
            else if (user.Role == UserRole.Teacher)
            {
                var teacher = new Teacher { UserId = user.Id };
            }
            else if (user.Role == UserRole.Accountant)
            {
                var accountant = new Accountant { UserId = user.Id };
            }
            else if (user.Role == UserRole.OfficeAssistant)
            {
                var assistant = new OfficeAssistant { UserId = user.Id };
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
