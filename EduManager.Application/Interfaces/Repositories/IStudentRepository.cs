using EduManager.Domain.Entities;

namespace EduManager.Application.Interfaces.Repositories
{
    public interface IStudentRepository
    {
        Task<Student?> GetByIdAsync(Guid id);
        Task<Student?> GetByUserIdAsync(Guid userId);
        Task<IEnumerable<Student>> GetAllAsync();
        Task<IEnumerable<Student>> GetByClassIdAsync(Guid classId);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(Student student);
    }
}
