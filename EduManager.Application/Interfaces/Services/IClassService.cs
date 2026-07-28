using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IClassService
    {
        Task<IEnumerable<ClassDto>> GetAllAsync();
        Task<ClassDto?> GetByIdAsync(Guid id);
        Task AddAsync(ClassDto classDto);
        Task UpdateAsync(ClassDto classDto);
        Task DeleteAsync(Guid id);
    }
}
