using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IBatchFeePlanService
    {
        Task<IEnumerable<BatchFeePlanDto>> GetAllAsync();
        Task<IEnumerable<BatchFeePlanDto>> GetByBatchAsync(Guid batchId);
        Task AddAsync(CreateBatchFeePlanDto dto);
        Task UpdateAsync(BatchFeePlanDto dto);
        Task DeleteAsync(Guid id);
    }
}
