namespace EduManager.Domain.Entities
{
    public class GradingScheme : BaseEntity
    {
        public string Grade { get; set; } = string.Empty;
        public decimal GradePoint { get; set; }
        public decimal MinPercentage { get; set; }
        public decimal MaxPercentage { get; set; }
        public string? Description { get; set; }
    }
}
