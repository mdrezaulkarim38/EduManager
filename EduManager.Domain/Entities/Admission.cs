namespace EduManager.Domain.Entities
{
    public class Admission : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? PreviousSchool { get; set; }
        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
        public DateTime? AdmissionDate { get; set; }
        public string Status { get; set; } = "Pending";
        public Guid? ClassId { get; set; }
        public SchoolClass? Class { get; set; }
        public string? AcademicYear { get; set; }
        public Guid? StudentId { get; set; }
        public Student? Student { get; set; }
        public string? Remarks { get; set; }
    }
}
