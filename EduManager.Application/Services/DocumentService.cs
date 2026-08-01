using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IGenericRepository<Document> _documentRepository;
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(IGenericRepository<Document> documentRepository, ILogger<DocumentService> logger)
        {
            _documentRepository = documentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<DocumentDto>> GetAllAsync()
        {
            var documents = await _documentRepository.GetAllAsync(d => d.Student, d => d.Student!.User);
            return documents.OrderByDescending(d => d.UploadedDate).Select(ToDto);
        }

        public async Task<IEnumerable<DocumentDto>> GetByStudentAsync(Guid studentId)
        {
            var documents = await _documentRepository.FindAsync(d => d.StudentId == studentId, d => d.Student, d => d.Student!.User);
            return documents.OrderByDescending(d => d.UploadedDate).Select(ToDto);
        }

        public async Task AddAsync(CreateDocumentDto dto)
        {
            var entity = new Document
            {
                StudentId = dto.StudentId,
                Title = dto.Title,
                DocumentType = dto.DocumentType,
                FilePath = dto.FilePath,
                Description = dto.Description,
                UploadedDate = DateTime.UtcNow,
                IsVerified = false
            };
            await _documentRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(DocumentDto dto)
        {
            var entity = await _documentRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.StudentId = dto.StudentId;
            entity.Title = dto.Title;
            entity.DocumentType = dto.DocumentType;
            entity.FilePath = dto.FilePath;
            entity.Description = dto.Description;
            entity.IsVerified = dto.IsVerified;
            await _documentRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _documentRepository.GetByIdAsync(id);
            if (entity != null) await _documentRepository.DeleteAsync(entity);
        }

        public async Task VerifyAsync(Guid id)
        {
            var entity = await _documentRepository.GetByIdAsync(id);
            if (entity == null) return;
            entity.IsVerified = true;
            await _documentRepository.UpdateAsync(entity);
        }

        private static DocumentDto ToDto(Document d)
        {
            return new DocumentDto
            {
                Id = d.Id,
                StudentId = d.StudentId,
                StudentName = d.Student?.User?.FullName,
                Title = d.Title,
                DocumentType = d.DocumentType,
                FilePath = d.FilePath,
                UploadedDate = d.UploadedDate,
                Description = d.Description,
                IsVerified = d.IsVerified
            };
        }
    }
}
