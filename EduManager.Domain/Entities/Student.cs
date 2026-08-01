namespace EduManager.Domain.Entities
{
    public class Student : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public Guid? ClassId { get; set; }
        public SchoolClass? SchoolClass { get; set; }
        public string? StudentIdNumber { get; set; }
        public string? ParentName { get; set; }
        public string? ParentPhone { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public ICollection<Result> Results { get; set; } = new List<Result>();
        public ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();
        public ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; } = new List<AssignmentSubmission>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<SemesterResult> SemesterResults { get; set; } = new List<SemesterResult>();
        public ICollection<MockTestResult> MockTestResults { get; set; } = new List<MockTestResult>();
    }
}
