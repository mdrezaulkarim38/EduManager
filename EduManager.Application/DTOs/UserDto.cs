using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public Guid? InstitutionId { get; set; }
    }
}
