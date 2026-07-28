namespace EduManager.Domain.Entities
{
    public class AssignmentSubmission : BaseEntity
    {
        public Guid AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = null!;
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;
        public string? FilePath { get; set; }
        public decimal? MarksObtained { get; set; }
        public string? Feedback { get; set; }
        public string Status { get; set; } = "Submitted";
    }
}
