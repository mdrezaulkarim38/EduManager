using EduManager.Domain.Enums;

namespace EduManager.Domain.Entities
{
    public class Enrollment : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public Guid ProgramId { get; set; }
        public AcademicProgram Program { get; set; } = null!;
        public Guid AcademicYearId { get; set; }
        public AcademicYear AcademicYear { get; set; } = null!;
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
        public string? Remarks { get; set; }
        public ICollection<CourseEnrollment> CourseEnrollments { get; set; } = new List<CourseEnrollment>();
    }
}
