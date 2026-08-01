using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAcademicProgramService
    {
        Task<IEnumerable<AcademicProgramDto>> GetAllAsync();
        Task<AcademicProgramDto?> GetByIdAsync(Guid id);
        Task AddAsync(AcademicProgramDto dto);
        Task UpdateAsync(AcademicProgramDto dto);
        Task DeleteAsync(Guid id);
    }
}
