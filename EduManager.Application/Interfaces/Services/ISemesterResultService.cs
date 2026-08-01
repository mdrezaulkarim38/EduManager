using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ISemesterResultService
    {
        Task<IEnumerable<SemesterResultDto>> GetAllAsync();
        Task<IEnumerable<SemesterResultDto>> GetByStudentAsync(Guid studentId);
        Task<IEnumerable<SemesterResultDto>> GetByTermAsync(Guid academicTermId);
        Task AddAsync(CreateSemesterResultDto dto);
        Task UpdateAsync(SemesterResultDto dto);
        Task DeleteAsync(Guid id);
        Task PublishAsync(Guid academicTermId);
        Task<TranscriptDto> GetTranscriptAsync(Guid studentId);
    }
}
