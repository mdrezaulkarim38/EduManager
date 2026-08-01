using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetAllAsync();
        Task<NotificationDto?> GetByIdAsync(Guid id);
        Task SendAsync(CreateNotificationDto dto);
        Task SendToStudentGuardiansAsync(Guid studentId, string subject, string body, string channel);
        Task DeleteAsync(Guid id);
    }
}
