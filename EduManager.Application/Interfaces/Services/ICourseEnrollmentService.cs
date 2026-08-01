using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ICourseEnrollmentService
    {
        Task<IEnumerable<CourseEnrollmentDto>> GetAllAsync();
        Task<IEnumerable<CourseEnrollmentDto>> GetByEnrollmentAsync(Guid enrollmentId);
        Task<IEnumerable<CourseEnrollmentDto>> GetByTermAsync(Guid academicTermId);
        Task AddAsync(CreateCourseEnrollmentDto dto);
        Task UpdateStatusAsync(Guid id, Domain.Enums.EnrollmentStatus status);
        Task DeleteAsync(Guid id);
    }
}
