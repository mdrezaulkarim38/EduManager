namespace EduManager.Domain.Entities
{
    public class BatchFeePlan : BaseEntity
    {
        public Guid BatchId { get; set; }
        public Batch Batch { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string? Description { get; set; }
    }
}
