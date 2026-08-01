using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllAsync();
        Task<IEnumerable<EventDto>> GetUpcomingAsync();
        Task AddAsync(CreateEventDto dto, Guid? organizerId);
        Task UpdateAsync(EventDto dto);
        Task DeleteAsync(Guid id);
    }
}
