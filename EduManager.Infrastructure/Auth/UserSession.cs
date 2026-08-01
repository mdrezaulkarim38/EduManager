namespace EduManager.Infrastructure.Auth
{
    public class UserSession
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public Guid? InstitutionId { get; set; }
    }
}
