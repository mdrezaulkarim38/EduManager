namespace EduManager.Domain.Entities
{
    public class Guardian : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string Relation { get; set; } = string.Empty;
        public string? Occupation { get; set; }
        public string? Address { get; set; }
        public bool IsPrimary { get; set; }
    }
}
