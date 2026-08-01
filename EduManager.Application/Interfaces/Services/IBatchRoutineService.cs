using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IBatchRoutineService
    {
        Task<IEnumerable<BatchRoutineDto>> GetAllAsync();
        Task<IEnumerable<BatchRoutineDto>> GetByBatchAsync(Guid batchId);
        Task AddAsync(CreateBatchRoutineDto dto);
        Task UpdateAsync(BatchRoutineDto dto);
        Task DeleteAsync(Guid id);
    }
}
