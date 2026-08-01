using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IDocumentService
    {
        Task<IEnumerable<DocumentDto>> GetAllAsync();
        Task<IEnumerable<DocumentDto>> GetByStudentAsync(Guid studentId);
        Task AddAsync(CreateDocumentDto dto);
        Task UpdateAsync(DocumentDto dto);
        Task DeleteAsync(Guid id);
        Task VerifyAsync(Guid id);
    }
}
