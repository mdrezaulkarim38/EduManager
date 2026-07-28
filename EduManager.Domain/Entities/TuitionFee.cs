namespace EduManager.Domain.Entities
{
    public class TuitionFee : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount => TotalAmount - PaidAmount;
        public DateTime DueDate { get; set; }
        public string? FeeType { get; set; }
        public string? Description { get; set; }
    }
}
