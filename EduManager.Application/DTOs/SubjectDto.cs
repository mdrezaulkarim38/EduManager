namespace EduManager.Application.DTOs
{
    public class SubjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? ClassName { get; set; }
        public string? TeacherName { get; set; }
    }
}
