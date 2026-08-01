namespace EduManager.Application.DTOs
{
    public class ExpenseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public Guid RecordedById { get; set; }
        public string? RecordedByName { get; set; }
        public bool IsApproved { get; set; }
    }

    public class CreateExpenseDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool IsApproved { get; set; }
    }
}
