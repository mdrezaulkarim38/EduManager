using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IClassRoutineService
    {
        Task<IEnumerable<ClassRoutineDto>> GetAllAsync();
        Task<IEnumerable<ClassRoutineDto>> GetByClassAsync(Guid classId);
        Task<IEnumerable<ClassRoutineDto>> GetByDayAsync(string dayOfWeek);
        Task AddAsync(CreateClassRoutineDto dto);
        Task UpdateAsync(ClassRoutineDto dto);
        Task DeleteAsync(Guid id);
    }
}
