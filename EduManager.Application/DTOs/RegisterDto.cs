using System.ComponentModel.DataAnnotations;
using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class RegisterDto
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, Compare("Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public string? Address { get; set; }
    }
}
