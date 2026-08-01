using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IGenericRepository<Assignment> _assignmentRepository;
        private readonly ILogger<AssignmentService> _logger;

        public AssignmentService(IGenericRepository<Assignment> assignmentRepository, ILogger<AssignmentService> logger)
        {
            _assignmentRepository = assignmentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AssignmentDto>> GetAllAsync()
        {
            var assignments = await _assignmentRepository.GetAllAsync(a => a.Subject, a => a.Class, a => a.Teacher, a => a.Teacher.User);
            return assignments.OrderByDescending(a => a.CreatedDate).Select(ToDto);
        }

        public async Task<AssignmentDto?> GetByIdAsync(Guid id)
        {
            var a = await _assignmentRepository.GetByIdAsync(id, a => a.Subject, a => a.Class, a => a.Teacher, a => a.Teacher.User);
            return a == null ? null : ToDto(a);
        }

        public async Task<IEnumerable<AssignmentDto>> GetByClassAsync(Guid classId)
        {
            var assignments = await _assignmentRepository.FindAsync(a => a.ClassId == classId, a => a.Subject, a => a.Class, a => a.Teacher, a => a.Teacher.User);
            return assignments.OrderByDescending(a => a.CreatedDate).Select(ToDto);
        }

        public async Task<IEnumerable<AssignmentDto>> GetByTeacherAsync(Guid teacherId)
        {
            var assignments = await _assignmentRepository.FindAsync(a => a.TeacherId == teacherId, a => a.Subject, a => a.Class, a => a.Teacher, a => a.Teacher.User);
            return assignments.OrderByDescending(a => a.CreatedDate).Select(ToDto);
        }

        public async Task AddAsync(CreateAssignmentDto dto)
        {
            var entity = new Assignment
            {
                Title = dto.Title,
                Description = dto.Description,
                SubjectId = dto.SubjectId,
                ClassId = dto.ClassId,
                TeacherId = dto.TeacherId,
                DueDate = dto.DueDate,
                MaxMarks = dto.MaxMarks,
                Instructions = dto.Instructions
            };
            await _assignmentRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(AssignmentDto dto)
        {
            var entity = await _assignmentRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.SubjectId = dto.SubjectId;
            entity.ClassId = dto.ClassId;
            entity.DueDate = dto.DueDate;
            entity.MaxMarks = dto.MaxMarks;
            entity.Instructions = dto.Instructions;
            await _assignmentRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _assignmentRepository.GetByIdAsync(id);
            if (entity != null) await _assignmentRepository.DeleteAsync(entity);
        }

        private static AssignmentDto ToDto(Assignment a)
        {
            return new AssignmentDto
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                SubjectId = a.SubjectId,
                SubjectName = a.Subject?.Name,
                ClassId = a.ClassId,
                ClassName = a.Class?.Name,
                TeacherId = a.TeacherId,
                TeacherName = a.Teacher?.User?.FullName,
                DueDate = a.DueDate,
                MaxMarks = a.MaxMarks,
                CreatedDate = a.CreatedDate,
                Instructions = a.Instructions,
                SubmissionCount = a.Submissions?.Count ?? 0
            };
        }
    }
}
