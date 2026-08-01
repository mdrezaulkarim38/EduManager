namespace EduManager.Domain.Entities
{
    public class SchoolClass : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Section { get; set; }
        public string? Description { get; set; }
        public Guid? AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public Guid? ProgramId { get; set; }
        public Guid? BatchId { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
