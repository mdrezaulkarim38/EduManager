namespace EduManager.Application.DTOs
{
    public class SemesterResultDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public Guid CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? CourseCode { get; set; }
        public decimal CreditHours { get; set; }
        public Guid AcademicTermId { get; set; }
        public string? TermName { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? Remarks { get; set; }
        public bool IsPublished { get; set; }
    }

    public class CreateSemesterResultDto
    {
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public Guid AcademicTermId { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Remarks { get; set; }
    }
}
