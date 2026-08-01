namespace EduManager.Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? HeadOfDepartmentId { get; set; }
        public Teacher? HeadOfDepartment { get; set; }
        public ICollection<AcademicProgram> Programs { get; set; } = new List<AcademicProgram>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
