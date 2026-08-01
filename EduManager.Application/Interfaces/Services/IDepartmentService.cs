using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllAsync();
        Task<DepartmentDto?> GetByIdAsync(Guid id);
        Task AddAsync(DepartmentDto dto);
        Task UpdateAsync(DepartmentDto dto);
        Task DeleteAsync(Guid id);
    }
}
