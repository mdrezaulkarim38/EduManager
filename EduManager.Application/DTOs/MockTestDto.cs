namespace EduManager.Application.DTOs
{
    public class MockTestDto
    {
        public Guid Id { get; set; }
        public Guid BatchId { get; set; }
        public string? BatchName { get; set; }
        public Guid? SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime TestDate { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal PassMarks { get; set; }
        public string? Description { get; set; }
        public int ResultCount { get; set; }
    }

    public class CreateMockTestDto
    {
        public Guid BatchId { get; set; }
        public Guid? SubjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime TestDate { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal PassMarks { get; set; }
        public string? Description { get; set; }
    }
}
