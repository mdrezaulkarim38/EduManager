using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class AssignmentSubmissionService : IAssignmentSubmissionService
    {
        private readonly IGenericRepository<AssignmentSubmission> _submissionRepository;
        private readonly ILogger<AssignmentSubmissionService> _logger;

        public AssignmentSubmissionService(IGenericRepository<AssignmentSubmission> submissionRepository, ILogger<AssignmentSubmissionService> logger)
        {
            _submissionRepository = submissionRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AssignmentSubmissionDto>> GetAllAsync()
        {
            var submissions = await _submissionRepository.GetAllAsync(
                s => s.Assignment, s => s.Student, s => s.Student.User);
            return submissions.OrderByDescending(s => s.SubmissionDate).Select(ToDto);
        }

        public async Task<IEnumerable<AssignmentSubmissionDto>> GetByAssignmentAsync(Guid assignmentId)
        {
            var submissions = await _submissionRepository.FindAsync(
                s => s.AssignmentId == assignmentId, s => s.Assignment, s => s.Student, s => s.Student.User);
            return submissions.OrderByDescending(s => s.SubmissionDate).Select(ToDto);
        }

        public async Task<IEnumerable<AssignmentSubmissionDto>> GetByStudentAsync(Guid studentId)
        {
            var submissions = await _submissionRepository.FindAsync(
                s => s.StudentId == studentId, s => s.Assignment, s => s.Student, s => s.Student.User);
            return submissions.OrderByDescending(s => s.SubmissionDate).Select(ToDto);
        }

        public async Task AddAsync(CreateAssignmentSubmissionDto dto)
        {
            var existing = await _submissionRepository.FindAsync(s => s.AssignmentId == dto.AssignmentId && s.StudentId == dto.StudentId);
            if (existing.Any()) return;

            var entity = new AssignmentSubmission
            {
                AssignmentId = dto.AssignmentId,
                StudentId = dto.StudentId,
                FilePath = dto.FilePath,
                Status = "Submitted"
            };
            await _submissionRepository.AddAsync(entity);
        }

        public async Task GradeAsync(GradeSubmissionDto dto)
        {
            var entity = await _submissionRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.MarksObtained = dto.MarksObtained;
            entity.Feedback = dto.Feedback;
            entity.Status = dto.Status;
            await _submissionRepository.UpdateAsync(entity);
        }

        private static AssignmentSubmissionDto ToDto(AssignmentSubmission s)
        {
            return new AssignmentSubmissionDto
            {
                Id = s.Id,
                AssignmentId = s.AssignmentId,
                AssignmentTitle = s.Assignment?.Title,
                StudentId = s.StudentId,
                StudentName = s.Student?.User?.FullName,
                SubmissionDate = s.SubmissionDate,
                FilePath = s.FilePath,
                MarksObtained = s.MarksObtained,
                Feedback = s.Feedback,
                Status = s.Status
            };
        }
    }
}
