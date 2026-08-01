using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentDto>> GetAllAsync();
        Task<EnrollmentDto?> GetByIdAsync(Guid id);
        Task AddAsync(CreateEnrollmentDto dto);
        Task UpdateAsync(EnrollmentDto dto);
        Task DeleteAsync(Guid id);
        Task<IEnumerable<EnrollmentDto>> GetByStudentAsync(Guid studentId);
    }
}
