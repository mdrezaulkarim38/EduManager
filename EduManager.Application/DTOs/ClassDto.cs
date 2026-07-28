namespace EduManager.Application.DTOs
{
    public class ClassDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Section { get; set; }
        public string? Description { get; set; }
        public int StudentCount { get; set; }
    }
}
