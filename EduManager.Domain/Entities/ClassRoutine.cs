namespace EduManager.Domain.Entities
{
    public class ClassRoutine : BaseEntity
    {
        public Guid ClassId { get; set; }
        public SchoolClass Class { get; set; } = null!;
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
