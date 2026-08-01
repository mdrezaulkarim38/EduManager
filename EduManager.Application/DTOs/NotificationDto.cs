namespace EduManager.Application.DTOs
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string RecipientType { get; set; } = "Guardian";
        public string? RecipientName { get; set; }
        public string? RecipientPhone { get; set; }
        public string? RecipientEmail { get; set; }
        public string Channel { get; set; } = "SMS";
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public Guid? RelatedStudentId { get; set; }
        public string? StudentName { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsSent { get; set; }
        public string Status { get; set; } = "Pending";
    }

    public class CreateNotificationDto
    {
        public string RecipientType { get; set; } = "Guardian";
        public string? RecipientName { get; set; }
        public string? RecipientPhone { get; set; }
        public string? RecipientEmail { get; set; }
        public string Channel { get; set; } = "SMS";
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public Guid? RelatedStudentId { get; set; }
    }
}
