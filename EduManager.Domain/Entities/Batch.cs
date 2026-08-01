namespace EduManager.Domain.Entities
{
    public class Batch : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string? Room { get; set; }
        public int Capacity { get; set; }
        public Guid? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public Guid? SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public Guid? AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }
        public ICollection<BatchFeePlan> FeePlans { get; set; } = new List<BatchFeePlan>();
        public ICollection<MockTest> MockTests { get; set; } = new List<MockTest>();
        public ICollection<BatchRoutine> Routines { get; set; } = new List<BatchRoutine>();
    }
}
