using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class AcademicProgramDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DegreeType DegreeType { get; set; }
        public int DurationYears { get; set; }
        public decimal TotalCredits { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public string? Description { get; set; }
    }
}
