namespace EduManager.Application.DTOs
{
    public class CertificateDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public string CertificateType { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FilePath { get; set; }
    }

    public class CreateCertificateDto
    {
        public Guid StudentId { get; set; }
        public string CertificateType { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public string CertificateNumber { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FilePath { get; set; }
    }
}
