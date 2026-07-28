namespace EduManager.Application.DTOs
{
    public class AttendanceDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Present";
        public string? Remarks { get; set; }
    }

    public class CreateAttendanceDto
    {
        public Guid StudentId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Present";
        public string? Remarks { get; set; }
    }
}
