namespace EduManager.Application.DTOs
{
    public class GuardianDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string Relation { get; set; } = string.Empty;
        public string? Occupation { get; set; }
        public string? Address { get; set; }
        public bool IsPrimary { get; set; }
    }
}
