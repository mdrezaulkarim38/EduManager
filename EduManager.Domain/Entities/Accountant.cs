namespace EduManager.Domain.Entities
{
    public class Accountant : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string? EmployeeId { get; set; }
        public ICollection<Payment> CollectedPayments { get; set; } = new List<Payment>();
    }
}
