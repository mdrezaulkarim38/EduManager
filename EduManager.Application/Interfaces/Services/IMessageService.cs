using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IMessageService
    {
        Task<IEnumerable<MessageDto>> GetInboxAsync(Guid userId);
        Task<IEnumerable<MessageDto>> GetSentAsync(Guid userId);
        Task SendAsync(SendMessageDto dto, Guid senderId);
        Task MarkAsReadAsync(Guid id);
        Task DeleteAsync(Guid id);
    }
}
