using EduManager.Domain.Enums;

namespace EduManager.Domain.Entities
{
    public class AcademicTerm : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public Guid AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; } = null!;
        public TermType TermType { get; set; }
        public int TermNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public string? Description { get; set; }
    }
}
