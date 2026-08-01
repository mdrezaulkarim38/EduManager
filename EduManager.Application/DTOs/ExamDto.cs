namespace EduManager.Application.DTOs
{
    public class ExamDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public Guid? ClassId { get; set; }
        public string? ClassName { get; set; }
        public Guid? SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal PassMarks { get; set; }
        public string ExamType { get; set; } = "Midterm";
        public string? AcademicYear { get; set; }
        public string? Description { get; set; }
    }

    public class CreateExamDto
    {
        public string Title { get; set; } = string.Empty;
        public Guid? ClassId { get; set; }
        public Guid? SubjectId { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal PassMarks { get; set; }
        public string ExamType { get; set; } = "Midterm";
        public string? AcademicYear { get; set; }
        public string? Description { get; set; }
    }
}
