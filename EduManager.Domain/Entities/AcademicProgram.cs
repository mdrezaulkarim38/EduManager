using EduManager.Domain.Enums;

namespace EduManager.Domain.Entities
{
    public class AcademicProgram : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public DegreeType DegreeType { get; set; }
        public int DurationYears { get; set; }
        public decimal TotalCredits { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public string? Description { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
