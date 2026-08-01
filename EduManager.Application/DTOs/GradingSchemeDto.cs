namespace EduManager.Application.DTOs
{
    public class GradingSchemeDto
    {
        public Guid Id { get; set; }
        public string Grade { get; set; } = string.Empty;
        public decimal GradePoint { get; set; }
        public decimal MinPercentage { get; set; }
        public decimal MaxPercentage { get; set; }
        public string? Description { get; set; }
    }
}
