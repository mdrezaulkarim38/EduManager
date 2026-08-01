namespace EduManager.Application.DTOs
{
    public class AssignmentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Guid? ClassId { get; set; }
        public string? ClassName { get; set; }
        public Guid TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public DateTime DueDate { get; set; }
        public decimal MaxMarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Instructions { get; set; }
        public int SubmissionCount { get; set; }
    }

    public class CreateAssignmentDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? SubjectId { get; set; }
        public Guid? ClassId { get; set; }
        public Guid TeacherId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal MaxMarks { get; set; }
        public string? Instructions { get; set; }
    }
}
