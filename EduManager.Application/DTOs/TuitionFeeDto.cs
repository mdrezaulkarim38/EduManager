namespace EduManager.Application.DTOs
{
    public class TuitionFeeDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime DueDate { get; set; }
        public string? FeeType { get; set; }
        public string? Status => RemainingAmount <= 0 ? "Paid" : "Pending";
    }

    public class CreateTuitionFeeDto
    {
        public Guid StudentId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime DueDate { get; set; }
        public string? FeeType { get; set; }
        public string? Description { get; set; }
    }
}
