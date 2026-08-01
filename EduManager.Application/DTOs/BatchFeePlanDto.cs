namespace EduManager.Application.DTOs
{
    public class BatchFeePlanDto
    {
        public Guid Id { get; set; }
        public Guid BatchId { get; set; }
        public string? BatchName { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string? Description { get; set; }
    }

    public class CreateBatchFeePlanDto
    {
        public Guid BatchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string? Description { get; set; }
    }
}
