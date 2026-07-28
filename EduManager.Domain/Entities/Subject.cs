namespace EduManager.Domain.Entities
{
    public class Subject : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Description { get; set; }
        public Guid? ClassId { get; set; }
        public SchoolClass? SchoolClass { get; set; }
        public Guid? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
    }
}
