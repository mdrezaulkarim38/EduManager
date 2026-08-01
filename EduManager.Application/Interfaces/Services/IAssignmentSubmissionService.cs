using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAssignmentSubmissionService
    {
        Task<IEnumerable<AssignmentSubmissionDto>> GetAllAsync();
        Task<IEnumerable<AssignmentSubmissionDto>> GetByAssignmentAsync(Guid assignmentId);
        Task<IEnumerable<AssignmentSubmissionDto>> GetByStudentAsync(Guid studentId);
        Task AddAsync(CreateAssignmentSubmissionDto dto);
        Task GradeAsync(GradeSubmissionDto dto);
    }
}
