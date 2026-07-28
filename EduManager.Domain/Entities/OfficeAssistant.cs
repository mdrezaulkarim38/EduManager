namespace EduManager.Domain.Entities
{
    public class OfficeAssistant : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
    }
}
