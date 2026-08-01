using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllAsync();
        Task<TeacherDto?> GetByUserIdAsync(Guid userId);
    }
}
