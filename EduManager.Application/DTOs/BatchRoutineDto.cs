namespace EduManager.Application.DTOs
{
    public class BatchRoutineDto
    {
        public Guid Id { get; set; }
        public Guid BatchId { get; set; }
        public string? BatchName { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public int PeriodNumber { get; set; }
        public Guid? SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public Guid? TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? RoomNumber { get; set; }
    }

    public class CreateBatchRoutineDto
    {
        public Guid BatchId { get; set; }
        public string DayOfWeek { get; set; } = string.Empty;
        public int PeriodNumber { get; set; }
        public Guid? SubjectId { get; set; }
        public Guid? TeacherId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? RoomNumber { get; set; }
    }
}
