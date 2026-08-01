using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class AcademicTermDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid AcademicYearId { get; set; }
        public string? AcademicYearName { get; set; }
        public TermType TermType { get; set; }
        public int TermNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public string? Description { get; set; }
    }
}
