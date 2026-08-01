using EduManager.Domain.Enums;

namespace EduManager.Domain.Entities
{
    public class CourseEnrollment : BaseEntity
    {
        public Guid EnrollmentId { get; set; }
        public Enrollment Enrollment { get; set; } = null!;
        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public Guid AcademicTermId { get; set; }
        public AcademicTerm AcademicTerm { get; set; } = null!;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    }
}
