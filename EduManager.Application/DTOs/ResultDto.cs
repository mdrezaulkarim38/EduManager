namespace EduManager.Application.DTOs
{
    public class ResultDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public Guid ExamId { get; set; }
        public string? ExamTitle { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? Remarks { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate { get; set; }
    }

    public class CreateResultDto
    {
        public Guid StudentId { get; set; }
        public Guid ExamId { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Remarks { get; set; }
    }
}
