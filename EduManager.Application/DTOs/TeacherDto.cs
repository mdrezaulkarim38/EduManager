namespace EduManager.Application.DTOs
{
    public class TeacherDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Qualification { get; set; }
        public DateTime? HireDate { get; set; }
    }
}
