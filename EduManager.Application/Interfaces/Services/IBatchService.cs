using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IBatchService
    {
        Task<IEnumerable<BatchDto>> GetAllAsync();
        Task<BatchDto?> GetByIdAsync(Guid id);
        Task AddAsync(CreateBatchDto dto);
        Task UpdateAsync(BatchDto dto);
        Task DeleteAsync(Guid id);
    }
}
