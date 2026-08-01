using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAcademicYearService
    {
        Task<IEnumerable<AcademicYearDto>> GetAllAsync();
        Task<AcademicYearDto?> GetByIdAsync(Guid id);
        Task<AcademicYearDto?> GetCurrentAsync();
        Task AddAsync(AcademicYearDto dto);
        Task UpdateAsync(AcademicYearDto dto);
        Task DeleteAsync(Guid id);
        Task SetCurrentAsync(Guid id);
    }
}
