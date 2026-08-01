namespace EduManager.Application.DTOs
{
    public class CourseDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal CreditHours { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public Guid ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public int? Year { get; set; }
        public int? Semester { get; set; }
        public string? Description { get; set; }
    }
}
