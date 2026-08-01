using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class CourseEnrollmentDto
    {
        public Guid Id { get; set; }
        public Guid EnrollmentId { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public Guid CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? CourseCode { get; set; }
        public decimal CreditHours { get; set; }
        public Guid AcademicTermId { get; set; }
        public string? TermName { get; set; }
        public EnrollmentStatus Status { get; set; }
    }

    public class CreateCourseEnrollmentDto
    {
        public Guid EnrollmentId { get; set; }
        public Guid CourseId { get; set; }
        public Guid AcademicTermId { get; set; }
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    }
}
