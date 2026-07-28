namespace EduManager.Domain.Entities
{
    public class Assignment : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid? SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public Guid? ClassId { get; set; }
        public SchoolClass? Class { get; set; }
        public Guid TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public decimal MaxMarks { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string? Instructions { get; set; }
        public ICollection<AssignmentSubmission> Submissions { get; set; } = new List<AssignmentSubmission>();
    }
}
