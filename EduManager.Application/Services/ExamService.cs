using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class ExamService : IExamService
    {
        private readonly IGenericRepository<Exam> _examRepository;
        private readonly ILogger<ExamService> _logger;

        public ExamService(IGenericRepository<Exam> examRepository, ILogger<ExamService> logger)
        {
            _examRepository = examRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ExamDto>> GetAllAsync()
        {
            var exams = await _examRepository.GetAllAsync(e => e.Class, e => e.Subject);
            return exams.OrderBy(e => e.ExamDate).Select(ToDto);
        }

        public async Task<ExamDto?> GetByIdAsync(Guid id)
        {
            var exam = await _examRepository.GetByIdAsync(id, e => e.Class, e => e.Subject);
            return exam == null ? null : ToDto(exam);
        }

        public async Task<IEnumerable<ExamDto>> GetByClassAsync(Guid classId)
        {
            var exams = await _examRepository.FindAsync(e => e.ClassId == classId, e => e.Class, e => e.Subject);
            return exams.OrderBy(e => e.ExamDate).Select(ToDto);
        }

        public async Task AddAsync(CreateExamDto dto)
        {
            var entity = new Exam
            {
                Title = dto.Title,
                ClassId = dto.ClassId,
                SubjectId = dto.SubjectId,
                ExamDate = dto.ExamDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                TotalMarks = dto.TotalMarks,
                PassMarks = dto.PassMarks,
                ExamType = dto.ExamType,
                AcademicYear = dto.AcademicYear,
                Description = dto.Description
            };
            await _examRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(ExamDto dto)
        {
            var entity = await _examRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Title = dto.Title;
            entity.ClassId = dto.ClassId;
            entity.SubjectId = dto.SubjectId;
            entity.ExamDate = dto.ExamDate;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.TotalMarks = dto.TotalMarks;
            entity.PassMarks = dto.PassMarks;
            entity.ExamType = dto.ExamType;
            entity.AcademicYear = dto.AcademicYear;
            entity.Description = dto.Description;
            await _examRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _examRepository.GetByIdAsync(id);
            if (entity != null) await _examRepository.DeleteAsync(entity);
        }

        private static ExamDto ToDto(Exam e)
        {
            return new ExamDto
            {
                Id = e.Id,
                Title = e.Title,
                ClassId = e.ClassId,
                ClassName = e.Class?.Name,
                SubjectId = e.SubjectId,
                SubjectName = e.Subject?.Name,
                ExamDate = e.ExamDate,
                StartTime = e.StartTime,
                EndTime = e.EndTime,
                TotalMarks = e.TotalMarks,
                PassMarks = e.PassMarks,
                ExamType = e.ExamType,
                AcademicYear = e.AcademicYear,
                Description = e.Description
            };
        }
    }
}
