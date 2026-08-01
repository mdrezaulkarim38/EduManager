using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IGradingSchemeService
    {
        Task<IEnumerable<GradingSchemeDto>> GetAllAsync();
        Task<GradingSchemeDto?> GetByIdAsync(Guid id);
        Task<GradingSchemeDto?> GetGradeForPercentageAsync(decimal percentage);
        Task AddAsync(GradingSchemeDto dto);
        Task UpdateAsync(GradingSchemeDto dto);
        Task DeleteAsync(Guid id);
    }
}
