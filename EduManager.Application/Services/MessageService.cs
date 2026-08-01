using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IGenericRepository<Message> _messageRepository;
        private readonly ILogger<MessageService> _logger;

        public MessageService(IGenericRepository<Message> messageRepository, ILogger<MessageService> logger)
        {
            _messageRepository = messageRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<MessageDto>> GetInboxAsync(Guid userId)
        {
            var messages = await _messageRepository.FindAsync(
                m => m.ReceiverId == userId, m => m.Sender, m => m.Receiver);
            return messages.OrderByDescending(m => m.SentDate).Select(ToDto);
        }

        public async Task<IEnumerable<MessageDto>> GetSentAsync(Guid userId)
        {
            var messages = await _messageRepository.FindAsync(
                m => m.SenderId == userId, m => m.Sender, m => m.Receiver);
            return messages.OrderByDescending(m => m.SentDate).Select(ToDto);
        }

        public async Task SendAsync(SendMessageDto dto, Guid senderId)
        {
            var entity = new Message
            {
                SenderId = senderId,
                ReceiverId = dto.ReceiverId,
                Subject = dto.Subject,
                Body = dto.Body,
                RelatedStudentId = dto.RelatedStudentId,
                SentDate = DateTime.UtcNow,
                IsRead = false
            };
            await _messageRepository.AddAsync(entity);
        }

        public async Task MarkAsReadAsync(Guid id)
        {
            var entity = await _messageRepository.GetByIdAsync(id);
            if (entity == null || entity.IsRead) return;

            entity.IsRead = true;
            entity.ReadDate = DateTime.UtcNow;
            await _messageRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _messageRepository.GetByIdAsync(id);
            if (entity != null) await _messageRepository.DeleteAsync(entity);
        }

        private static MessageDto ToDto(Message m)
        {
            return new MessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                SenderName = m.Sender?.FullName,
                ReceiverId = m.ReceiverId,
                ReceiverName = m.Receiver?.FullName,
                Subject = m.Subject,
                Body = m.Body,
                SentDate = m.SentDate,
                IsRead = m.IsRead,
                ReadDate = m.ReadDate,
                RelatedStudentId = m.RelatedStudentId
            };
        }
    }
}
