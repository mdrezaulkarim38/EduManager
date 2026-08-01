namespace EduManager.Application.DTOs
{
    public class AssignmentSubmissionDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string? AssignmentTitle { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string? FilePath { get; set; }
        public decimal? MarksObtained { get; set; }
        public string? Feedback { get; set; }
        public string Status { get; set; } = "Submitted";
    }

    public class CreateAssignmentSubmissionDto
    {
        public Guid AssignmentId { get; set; }
        public Guid StudentId { get; set; }
        public string? FilePath { get; set; }
        public string? Feedback { get; set; }
    }

    public class GradeSubmissionDto
    {
        public Guid Id { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Feedback { get; set; }
        public string Status { get; set; } = "Graded";
    }
}
