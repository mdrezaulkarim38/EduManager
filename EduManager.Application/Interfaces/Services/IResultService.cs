using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IResultService
    {
        Task<IEnumerable<ResultDto>> GetAllAsync();
        Task<IEnumerable<ResultDto>> GetByExamAsync(Guid examId);
        Task<IEnumerable<ResultDto>> GetByStudentAsync(Guid studentId);
        Task AddAsync(CreateResultDto dto);
        Task UpdateAsync(ResultDto dto);
        Task DeleteAsync(Guid id);
        Task PublishAsync(Guid examId);
    }
}
