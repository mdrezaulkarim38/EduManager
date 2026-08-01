namespace EduManager.Domain.Entities
{
    public class MockTest : BaseEntity
    {
        public Guid BatchId { get; set; }
        public Batch Batch { get; set; } = null!;
        public Guid? SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime TestDate { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal PassMarks { get; set; }
        public string? Description { get; set; }
        public ICollection<MockTestResult> Results { get; set; } = new List<MockTestResult>();
    }
}
