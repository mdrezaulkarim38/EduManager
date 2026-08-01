using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface INoticeService
    {
        Task<IEnumerable<NoticeDto>> GetAllAsync();
        Task<IEnumerable<NoticeDto>> GetActiveAsync();
        Task AddAsync(CreateNoticeDto dto, Guid authorId);
        Task UpdateAsync(NoticeDto dto);
        Task DeleteAsync(Guid id);
    }
}
