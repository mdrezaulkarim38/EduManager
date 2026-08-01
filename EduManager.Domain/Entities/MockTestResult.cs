namespace EduManager.Domain.Entities
{
    public class MockTestResult : BaseEntity
    {
        public Guid MockTestId { get; set; }
        public MockTest MockTest { get; set; } = null!;
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public string? Remarks { get; set; }
    }
}
