using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class EnrollmentDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public Guid ProgramId { get; set; }
        public string? ProgramName { get; set; }
        public Guid AcademicYearId { get; set; }
        public string? AcademicYearName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public EnrollmentStatus Status { get; set; }
        public string? Remarks { get; set; }
        public int CourseCount { get; set; }
    }

    public class CreateEnrollmentDto
    {
        public Guid StudentId { get; set; }
        public Guid ProgramId { get; set; }
        public Guid AcademicYearId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
        public string? Remarks { get; set; }
    }
}
