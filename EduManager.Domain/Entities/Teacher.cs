namespace EduManager.Domain.Entities
{
    public class Teacher : BaseEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string? Qualification { get; set; }
        public DateTime? HireDate { get; set; }
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
