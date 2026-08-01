using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAcademicTermService
    {
        Task<IEnumerable<AcademicTermDto>> GetAllAsync();
        Task<AcademicTermDto?> GetByIdAsync(Guid id);
        Task<AcademicTermDto?> GetCurrentAsync();
        Task AddAsync(AcademicTermDto dto);
        Task UpdateAsync(AcademicTermDto dto);
        Task DeleteAsync(Guid id);
        Task SetCurrentAsync(Guid id);
    }
}
