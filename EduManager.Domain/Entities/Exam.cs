namespace EduManager.Domain.Entities
{
    public class Exam : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public Guid? ClassId { get; set; }
        public SchoolClass? Class { get; set; }
        public Guid? SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal PassMarks { get; set; }
        public string ExamType { get; set; } = "Midterm";
        public string? AcademicYear { get; set; }
        public string? Description { get; set; }
        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
