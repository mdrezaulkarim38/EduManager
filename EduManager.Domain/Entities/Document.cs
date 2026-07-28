namespace EduManager.Domain.Entities
{
    public class Document : BaseEntity
    {
        public Guid? StudentId { get; set; }
        public Student? Student { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
        public bool IsVerified { get; set; }
    }
}
