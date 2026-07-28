namespace EduManager.Domain.Entities
{
    public class Attendance : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Present";
        public string? Remarks { get; set; }
    }
}
