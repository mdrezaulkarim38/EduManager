using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ISubjectService
    {
        Task<IEnumerable<SubjectDto>> GetAllAsync();
        Task<IEnumerable<SubjectDto>> GetByClassAsync(Guid classId);
    }
}
