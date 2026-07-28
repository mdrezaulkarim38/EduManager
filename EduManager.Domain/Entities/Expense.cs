namespace EduManager.Domain.Entities
{
    public class Expense : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public Guid RecordedById { get; set; }
        public User RecordedBy { get; set; } = null!;
        public bool IsApproved { get; set; }
    }
}
