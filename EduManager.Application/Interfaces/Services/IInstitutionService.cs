using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IInstitutionService
    {
        Task<InstitutionDto?> GetAsync();
        Task<InstitutionDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<InstitutionDto>> GetAllAsync();
        Task SaveAsync(InstitutionDto dto);
        Task CreateAsync(InstitutionDto dto);
        Task UpdateAsync(InstitutionDto dto);
        Task SetActiveAsync(Guid id, bool isActive);
    }
}
