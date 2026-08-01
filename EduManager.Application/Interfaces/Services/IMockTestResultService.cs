using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IMockTestResultService
    {
        Task<IEnumerable<MockTestResultDto>> GetAllAsync();
        Task<IEnumerable<MockTestResultDto>> GetByMockTestAsync(Guid mockTestId);
        Task AddAsync(CreateMockTestResultDto dto);
        Task UpdateAsync(MockTestResultDto dto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<BatchPerformanceDto>> GetBatchPerformanceAsync(Guid batchId);
    }
}
