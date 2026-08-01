namespace EduManager.Application.DTOs
{
    public class DocumentDto
    {
        public Guid Id { get; set; }
        public Guid? StudentId { get; set; }
        public string? StudentName { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadedDate { get; set; }
        public string? Description { get; set; }
        public bool IsVerified { get; set; }
    }

    public class CreateDocumentDto
    {
        public Guid? StudentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
