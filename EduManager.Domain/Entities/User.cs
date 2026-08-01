using EduManager.Domain.Enums;

namespace EduManager.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }

        public Guid? InstitutionId { get; set; }
        public Institution? Institution { get; set; }

        public Student? Student { get; set; }
        public Teacher? Teacher { get; set; }
        public Accountant? Accountant { get; set; }
        public OfficeAssistant? OfficeAssistant { get; set; }
    }
}
