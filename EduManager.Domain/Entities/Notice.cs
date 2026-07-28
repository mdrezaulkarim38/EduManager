namespace EduManager.Domain.Entities
{
    public class Notice : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiryDate { get; set; }
        public string? TargetRole { get; set; }
        public Guid AuthorId { get; set; }
        public User Author { get; set; } = null!;
        public string? Priority { get; set; }
    }
}
