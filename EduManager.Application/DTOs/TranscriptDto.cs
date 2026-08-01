namespace EduManager.Application.DTOs
{
    public class TranscriptItemDto
    {
        public Guid CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public decimal CreditHours { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public decimal? GradePoint { get; set; }
        public Guid AcademicTermId { get; set; }
        public string? TermName { get; set; }
    }

    public class TranscriptDto
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? StudentIdNumber { get; set; }
        public Guid ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal TotalGradePoints { get; set; }
        public decimal CGPA { get; set; }
        public List<TranscriptItemDto> Items { get; set; } = new();
    }
}
