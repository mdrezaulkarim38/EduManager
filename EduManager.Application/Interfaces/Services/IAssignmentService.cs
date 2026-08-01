using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAssignmentService
    {
        Task<IEnumerable<AssignmentDto>> GetAllAsync();
        Task<AssignmentDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<AssignmentDto>> GetByClassAsync(Guid classId);
        Task<IEnumerable<AssignmentDto>> GetByTeacherAsync(Guid teacherId);
        Task AddAsync(CreateAssignmentDto dto);
        Task UpdateAsync(AssignmentDto dto);
        Task DeleteAsync(Guid id);
    }
}
