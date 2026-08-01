using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class NoticeService : INoticeService
    {
        private readonly IGenericRepository<Notice> _noticeRepository;
        private readonly ILogger<NoticeService> _logger;

        public NoticeService(IGenericRepository<Notice> noticeRepository, ILogger<NoticeService> logger)
        {
            _noticeRepository = noticeRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<NoticeDto>> GetAllAsync()
        {
            var notices = await _noticeRepository.GetAllAsync(n => n.Author);
            return notices.OrderByDescending(n => n.PublishedDate).Select(ToDto);
        }

        public async Task<IEnumerable<NoticeDto>> GetActiveAsync()
        {
            var notices = await _noticeRepository.FindAsync(
                n => n.ExpiryDate == null || n.ExpiryDate >= DateTime.UtcNow, n => n.Author);
            return notices.OrderByDescending(n => n.PublishedDate).Select(ToDto);
        }

        public async Task AddAsync(CreateNoticeDto dto, Guid authorId)
        {
            var entity = new Notice
            {
                Title = dto.Title,
                Content = dto.Content,
                ExpiryDate = dto.ExpiryDate,
                TargetRole = dto.TargetRole,
                Priority = dto.Priority,
                AuthorId = authorId,
                PublishedDate = DateTime.UtcNow
            };
            await _noticeRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(NoticeDto dto)
        {
            var entity = await _noticeRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Title = dto.Title;
            entity.Content = dto.Content;
            entity.ExpiryDate = dto.ExpiryDate;
            entity.TargetRole = dto.TargetRole;
            entity.Priority = dto.Priority;
            await _noticeRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _noticeRepository.GetByIdAsync(id);
            if (entity != null) await _noticeRepository.DeleteAsync(entity);
        }

        private static NoticeDto ToDto(Notice n)
        {
            return new NoticeDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                PublishedDate = n.PublishedDate,
                ExpiryDate = n.ExpiryDate,
                TargetRole = n.TargetRole,
                AuthorId = n.AuthorId,
                AuthorName = n.Author?.FullName,
                Priority = n.Priority
            };
        }
    }
}
