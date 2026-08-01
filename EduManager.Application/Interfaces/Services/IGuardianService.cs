using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IGuardianService
    {
        Task<IEnumerable<GuardianDto>> GetAllAsync();
        Task<IEnumerable<GuardianDto>> GetByStudentAsync(Guid studentId);
        Task AddAsync(GuardianDto dto);
        Task UpdateAsync(GuardianDto dto);
        Task DeleteAsync(Guid id);
    }
}
