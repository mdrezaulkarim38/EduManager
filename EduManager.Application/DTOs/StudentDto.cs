namespace EduManager.Application.DTOs
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? StudentIdNumber { get; set; }
        public string? ParentName { get; set; }
        public string? ParentPhone { get; set; }
        public string? ClassName { get; set; }
        public Guid? ClassId { get; set; }
    }
}
