using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(Guid id);
        Task AddAsync(CourseDto dto);
        Task UpdateAsync(CourseDto dto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<CourseDto>> GetByProgramAsync(Guid programId);
    }
}
