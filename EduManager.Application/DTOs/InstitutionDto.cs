using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class InstitutionDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public InstitutionType Type { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? LogoPath { get; set; }
        public DateTime? EstablishedYear { get; set; }
        public Guid? CurrentAcademicYearId { get; set; }
        public string? CurrentAcademicYearName { get; set; }
        public string? Tagline { get; set; }
        public string? Description { get; set; }
    }
}
