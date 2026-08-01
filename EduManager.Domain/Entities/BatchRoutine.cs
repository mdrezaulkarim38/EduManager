namespace EduManager.Domain.Entities
{
    public class BatchRoutine : BaseEntity
    {
        public Guid BatchId { get; set; }
        public Batch Batch { get; set; } = null!;
        public string DayOfWeek { get; set; } = string.Empty;
        public int PeriodNumber { get; set; }
        public Guid? SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public Guid? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? RoomNumber { get; set; }
    }
}
