namespace EduManager.Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal CreditHours { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public Guid ProgramId { get; set; }
        public AcademicProgram Program { get; set; } = null!;
        public int? Year { get; set; }
        public int? Semester { get; set; }
        public string? Description { get; set; }
        public ICollection<CourseEnrollment> Enrollments { get; set; } = new List<CourseEnrollment>();
    }
}
