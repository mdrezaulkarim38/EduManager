using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IGenericRepository<Notification> _notificationRepository;
        private readonly IGenericRepository<Guardian> _guardianRepository;
        private readonly IGenericRepository<Student> _studentRepository;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IGenericRepository<Notification> notificationRepository,
            IGenericRepository<Guardian> guardianRepository,
            IGenericRepository<Student> studentRepository,
            ILogger<NotificationService> logger)
        {
            _notificationRepository = notificationRepository;
            _guardianRepository = guardianRepository;
            _studentRepository = studentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<NotificationDto>> GetAllAsync()
        {
            var notifications = await _notificationRepository.GetAllAsync(n => n.RelatedStudent);
            return notifications.OrderByDescending(n => n.SentAt).Select(ToDto);
        }

        public async Task<NotificationDto?> GetByIdAsync(Guid id)
        {
            var notification = await _notificationRepository.GetByIdAsync(id, n => n.RelatedStudent);
            return notification == null ? null : ToDto(notification);
        }

        public async Task SendAsync(CreateNotificationDto dto)
        {
            var entity = new Notification
            {
                RecipientType = dto.RecipientType,
                RecipientName = dto.RecipientName,
                RecipientPhone = dto.RecipientPhone,
                RecipientEmail = dto.RecipientEmail,
                Channel = dto.Channel,
                Subject = dto.Subject,
                Body = dto.Body,
                RelatedStudentId = dto.RelatedStudentId,
                SentAt = DateTime.UtcNow,
                IsSent = true,
                Status = "Sent"
            };

            var student = dto.RelatedStudentId.HasValue
                ? await _studentRepository.GetByIdAsync(dto.RelatedStudentId.Value)
                : null;
            entity.GuardianId = null;
            if (dto.RecipientType == "Guardian" && student != null)
            {
                var guardians = await _guardianRepository.FindAsync(g => g.StudentId == student.Id);
                var primary = guardians.FirstOrDefault(g => g.IsPrimary) ?? guardians.FirstOrDefault();
                if (primary != null)
                {
                    entity.GuardianId = primary.Id;
                    entity.RecipientName ??= primary.Name;
                    entity.RecipientPhone ??= primary.Phone;
                    entity.RecipientEmail ??= primary.Email;
                }
            }

            await _notificationRepository.AddAsync(entity);
        }

        public async Task SendToStudentGuardiansAsync(Guid studentId, string subject, string body, string channel)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null) return;

            var guardians = await _guardianRepository.FindAsync(g => g.StudentId == studentId);
            foreach (var guardian in guardians)
            {
                await _notificationRepository.AddAsync(new Notification
                {
                    RecipientType = "Guardian",
                    RecipientName = guardian.Name,
                    RecipientPhone = guardian.Phone,
                    RecipientEmail = guardian.Email,
                    Channel = channel,
                    Subject = subject,
                    Body = body,
                    RelatedStudentId = studentId,
                    GuardianId = guardian.Id,
                    SentAt = DateTime.UtcNow,
                    IsSent = true,
                    Status = "Sent"
                });
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _notificationRepository.GetByIdAsync(id);
            if (entity != null) await _notificationRepository.DeleteAsync(entity);
        }

        private static NotificationDto ToDto(Notification n)
        {
            return new NotificationDto
            {
                Id = n.Id,
                RecipientType = n.RecipientType,
                RecipientName = n.RecipientName,
                RecipientPhone = n.RecipientPhone,
                RecipientEmail = n.RecipientEmail,
                Channel = n.Channel,
                Subject = n.Subject,
                Body = n.Body,
                RelatedStudentId = n.RelatedStudentId,
                StudentName = n.RelatedStudent?.User?.FullName,
                SentAt = n.SentAt,
                IsSent = n.IsSent,
                Status = n.Status
            };
        }
    }
}
