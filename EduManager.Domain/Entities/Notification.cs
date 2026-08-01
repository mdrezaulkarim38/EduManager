namespace EduManager.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public string RecipientType { get; set; } = "Guardian";
        public string? RecipientName { get; set; }
        public string? RecipientPhone { get; set; }
        public string? RecipientEmail { get; set; }
        public string Channel { get; set; } = "SMS";
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public Guid? RelatedStudentId { get; set; }
        public Student? RelatedStudent { get; set; }
        public Guid? GuardianId { get; set; }
        public Guardian? Guardian { get; set; }
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsSent { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
