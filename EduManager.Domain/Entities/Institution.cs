using EduManager.Domain.Enums;

namespace EduManager.Domain.Entities
{
    public class Institution : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public InstitutionType Type { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        public string? LogoPath { get; set; }
        public DateTime? EstablishedYear { get; set; }
        public Guid? CurrentAcademicYearId { get; set; }
        public AcademicYear? CurrentAcademicYear { get; set; }
        public string? Tagline { get; set; }
        public string? Description { get; set; }
    }
}
