using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class ResultService : IResultService
    {
        private readonly IGenericRepository<Result> _resultRepository;
        private readonly IGenericRepository<Exam> _examRepository;
        private readonly IGradingSchemeService _gradingSchemeService;
        private readonly ILogger<ResultService> _logger;

        public ResultService(
            IGenericRepository<Result> resultRepository,
            IGenericRepository<Exam> examRepository,
            IGradingSchemeService gradingSchemeService,
            ILogger<ResultService> logger)
        {
            _resultRepository = resultRepository;
            _examRepository = examRepository;
            _gradingSchemeService = gradingSchemeService;
            _logger = logger;
        }

        public async Task<IEnumerable<ResultDto>> GetAllAsync()
        {
            var results = await _resultRepository.GetAllAsync(r => r.Student, r => r.Student.User, r => r.Exam);
            return results.Select(ToDto);
        }

        public async Task<IEnumerable<ResultDto>> GetByExamAsync(Guid examId)
        {
            var results = await _resultRepository.FindAsync(r => r.ExamId == examId, r => r.Student, r => r.Student.User, r => r.Exam);
            return results.Select(ToDto);
        }

        public async Task<IEnumerable<ResultDto>> GetByStudentAsync(Guid studentId)
        {
            var results = await _resultRepository.FindAsync(r => r.StudentId == studentId, r => r.Student, r => r.Student.User, r => r.Exam);
            return results.OrderBy(r => r.Exam?.ExamDate).Select(ToDto);
        }

        public async Task AddAsync(CreateResultDto dto)
        {
            var existing = await _resultRepository.FindAsync(r => r.StudentId == dto.StudentId && r.ExamId == dto.ExamId);
            if (existing.Any()) return;

            var exam = await _examRepository.GetByIdAsync(dto.ExamId);
            var percentage = exam != null && exam.TotalMarks > 0 ? (dto.MarksObtained / exam.TotalMarks) * 100 : 0;
            var scheme = await _gradingSchemeService.GetGradeForPercentageAsync(percentage);

            var entity = new Result
            {
                StudentId = dto.StudentId,
                ExamId = dto.ExamId,
                MarksObtained = dto.MarksObtained,
                Grade = scheme?.Grade,
                GradePoint = scheme?.GradePoint,
                Remarks = dto.Remarks
            };
            await _resultRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(ResultDto dto)
        {
            var entity = await _resultRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            var exam = await _examRepository.GetByIdAsync(entity.ExamId);
            var percentage = exam != null && exam.TotalMarks > 0 ? (dto.MarksObtained / exam.TotalMarks) * 100 : 0;
            var scheme = await _gradingSchemeService.GetGradeForPercentageAsync(percentage);

            entity.MarksObtained = dto.MarksObtained;
            entity.Grade = scheme?.Grade;
            entity.GradePoint = scheme?.GradePoint;
            entity.Remarks = dto.Remarks;
            await _resultRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _resultRepository.GetByIdAsync(id);
            if (entity != null) await _resultRepository.DeleteAsync(entity);
        }

        public async Task PublishAsync(Guid examId)
        {
            var results = await _resultRepository.FindAsync(r => r.ExamId == examId);
            foreach (var result in results)
            {
                result.IsPublished = true;
                result.PublishedDate = DateTime.UtcNow;
                await _resultRepository.UpdateAsync(result);
            }
        }

        private static ResultDto ToDto(Result r)
        {
            return new ResultDto
            {
                Id = r.Id,
                StudentId = r.StudentId,
                StudentName = r.Student?.User?.FullName,
                ExamId = r.ExamId,
                ExamTitle = r.Exam?.Title,
                MarksObtained = r.MarksObtained,
                Grade = r.Grade,
                GradePoint = r.GradePoint,
                Remarks = r.Remarks,
                IsPublished = r.IsPublished,
                PublishedDate = r.PublishedDate
            };
        }
    }
}
