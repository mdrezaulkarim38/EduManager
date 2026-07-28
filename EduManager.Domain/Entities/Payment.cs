namespace EduManager.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? Remarks { get; set; }
        public Guid? CollectedById { get; set; }
        public Accountant? CollectedBy { get; set; }
    }
}
