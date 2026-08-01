using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class EventService : IEventService
    {
        private readonly IGenericRepository<Event> _eventRepository;
        private readonly ILogger<EventService> _logger;

        public EventService(IGenericRepository<Event> eventRepository, ILogger<EventService> logger)
        {
            _eventRepository = eventRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<EventDto>> GetAllAsync()
        {
            var events = await _eventRepository.GetAllAsync(e => e.Organizer);
            return events.OrderBy(e => e.EventDate).Select(ToDto);
        }

        public async Task<IEnumerable<EventDto>> GetUpcomingAsync()
        {
            var events = await _eventRepository.FindAsync(e => e.EventDate >= DateTime.UtcNow, e => e.Organizer);
            return events.OrderBy(e => e.EventDate).Select(ToDto);
        }

        public async Task AddAsync(CreateEventDto dto, Guid? organizerId)
        {
            var entity = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                EventDate = dto.EventDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Location = dto.Location,
                OrganizerId = organizerId
            };
            await _eventRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(EventDto dto)
        {
            var entity = await _eventRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.EventDate = dto.EventDate;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.Location = dto.Location;
            await _eventRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _eventRepository.GetByIdAsync(id);
            if (entity != null) await _eventRepository.DeleteAsync(entity);
        }

        private static EventDto ToDto(Event e)
        {
            return new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                EventDate = e.EventDate,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                Location = e.Location,
                OrganizerId = e.OrganizerId,
                OrganizerName = e.Organizer?.FullName
            };
        }
    }
}
