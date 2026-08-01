using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IExamService
    {
        Task<IEnumerable<ExamDto>> GetAllAsync();
        Task<ExamDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ExamDto>> GetByClassAsync(Guid classId);
        Task AddAsync(CreateExamDto dto);
        Task UpdateAsync(ExamDto dto);
        Task DeleteAsync(Guid id);
    }
}
