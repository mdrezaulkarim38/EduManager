namespace EduManager.Domain.Entities
{
    public class Result : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public Guid ExamId { get; set; }
        public Exam Exam { get; set; } = null!;
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? Remarks { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}
