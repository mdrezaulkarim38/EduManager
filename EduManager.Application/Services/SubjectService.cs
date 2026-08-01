using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly IGenericRepository<Subject> _subjectRepository;
        private readonly ILogger<SubjectService> _logger;

        public SubjectService(IGenericRepository<Subject> subjectRepository, ILogger<SubjectService> logger)
        {
            _subjectRepository = subjectRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<SubjectDto>> GetAllAsync()
        {
            var subjects = await _subjectRepository.GetAllAsync(s => s.SchoolClass, s => s.Teacher, s => s.Teacher!.User);
            return subjects.Select(s => new SubjectDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                Description = s.Description,
                ClassName = s.SchoolClass?.Name,
                TeacherName = s.Teacher?.User?.FullName
            });
        }

        public async Task<IEnumerable<SubjectDto>> GetByClassAsync(Guid classId)
        {
            var subjects = await _subjectRepository.FindAsync(s => s.ClassId == classId, s => s.SchoolClass, s => s.Teacher, s => s.Teacher!.User);
            return subjects.Select(s => new SubjectDto
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                Description = s.Description,
                ClassName = s.SchoolClass?.Name,
                TeacherName = s.Teacher?.User?.FullName
            });
        }
    }
}
