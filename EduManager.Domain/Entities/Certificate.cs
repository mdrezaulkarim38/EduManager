namespace EduManager.Domain.Entities
{
    public class Certificate : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = null!;
        public string CertificateType { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FilePath { get; set; }
    }
}
