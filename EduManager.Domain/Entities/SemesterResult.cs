namespace EduManager.Domain.Entities
{
    public class SemesterResult : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public Guid AcademicTermId { get; set; }
        public AcademicTerm AcademicTerm { get; set; } = null!;
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public decimal? GradePoint { get; set; }
        public string? Remarks { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}
