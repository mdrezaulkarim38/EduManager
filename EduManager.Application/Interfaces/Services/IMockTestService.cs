using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IMockTestService
    {
        Task<IEnumerable<MockTestDto>> GetAllAsync();
        Task<MockTestDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<MockTestDto>> GetByBatchAsync(Guid batchId);
        Task AddAsync(CreateMockTestDto dto);
        Task UpdateAsync(MockTestDto dto);
        Task DeleteAsync(Guid id);
    }
}
