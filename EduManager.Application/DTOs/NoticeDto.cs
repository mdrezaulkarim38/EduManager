namespace EduManager.Application.DTOs
{
    public class NoticeDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? TargetRole { get; set; }
        public Guid AuthorId { get; set; }
        public string? AuthorName { get; set; }
        public string? Priority { get; set; }
    }

    public class CreateNoticeDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
        public string? TargetRole { get; set; }
        public string? Priority { get; set; }
    }
}
