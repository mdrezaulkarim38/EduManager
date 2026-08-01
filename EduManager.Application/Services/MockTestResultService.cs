using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class MockTestResultService : IMockTestResultService
    {
        private readonly IGenericRepository<MockTestResult> _resultRepository;
        private readonly IGenericRepository<MockTest> _mockTestRepository;
        private readonly IGradingSchemeService _gradingSchemeService;
        private readonly ILogger<MockTestResultService> _logger;

        public MockTestResultService(
            IGenericRepository<MockTestResult> resultRepository,
            IGenericRepository<MockTest> mockTestRepository,
            IGradingSchemeService gradingSchemeService,
            ILogger<MockTestResultService> logger)
        {
            _resultRepository = resultRepository;
            _mockTestRepository = mockTestRepository;
            _gradingSchemeService = gradingSchemeService;
            _logger = logger;
        }

        public async Task<IEnumerable<MockTestResultDto>> GetAllAsync()
        {
            var results = await _resultRepository.GetAllAsync(
                r => r.MockTest,
                r => r.Student,
                r => r.Student.User);
            return results.Select(ToDto);
        }

        public async Task<IEnumerable<MockTestResultDto>> GetByMockTestAsync(Guid mockTestId)
        {
            var results = await _resultRepository.FindAsync(
                r => r.MockTestId == mockTestId,
                r => r.MockTest,
                r => r.Student,
                r => r.Student.User);
            return results.Select(ToDto);
        }

        public async Task AddAsync(CreateMockTestResultDto dto)
        {
            var existing = await _resultRepository.FindAsync(
                r => r.MockTestId == dto.MockTestId && r.StudentId == dto.StudentId);
            if (existing.Any()) return;

            var mockTest = await _mockTestRepository.GetByIdAsync(dto.MockTestId);
            var scheme = await GetGradeAsync(mockTest, dto.MarksObtained);

            var entity = new MockTestResult
            {
                MockTestId = dto.MockTestId,
                StudentId = dto.StudentId,
                MarksObtained = dto.MarksObtained,
                Grade = scheme,
                Remarks = dto.Remarks
            };
            await _resultRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(MockTestResultDto dto)
        {
            var entity = await _resultRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            var mockTest = await _mockTestRepository.GetByIdAsync(entity.MockTestId);
            var scheme = await GetGradeAsync(mockTest, dto.MarksObtained);

            entity.MarksObtained = dto.MarksObtained;
            entity.Grade = scheme;
            entity.Remarks = dto.Remarks;
            await _resultRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _resultRepository.GetByIdAsync(id);
            if (entity != null) await _resultRepository.DeleteAsync(entity);
        }

        public async Task<IEnumerable<BatchPerformanceDto>> GetBatchPerformanceAsync(Guid batchId)
        {
            var tests = await _mockTestRepository.FindAsync(
                m => m.BatchId == batchId,
                m => m.Results,
                m => m.Results.Select(r => r.Student),
                m => m.Results.Select(r => r.Student.User));

            var results = tests.SelectMany(m => m.Results).ToList();
            var totalPossible = tests.Sum(t => t.TotalMarks);

            return results
                .GroupBy(r => r.StudentId)
                .Select(g =>
                {
                    var student = g.First().Student;
                    var obtained = g.Sum(r => r.MarksObtained);
                    var testsTaken = g.Count();
                    var percentage = totalPossible > 0 ? (obtained / totalPossible) * 100 : 0;
                    return new BatchPerformanceDto
                    {
                        StudentId = g.Key,
                        StudentName = student?.User?.FullName,
                        TestsTaken = testsTaken,
                        TotalObtained = obtained,
                        TotalPossible = totalPossible,
                        AveragePercentage = Math.Round(percentage, 2),
                        AverageGrade = DeriveGrade(percentage)
                    };
                })
                .OrderByDescending(p => p.AveragePercentage)
                .ToList();
        }

        private async Task<string?> GetGradeAsync(MockTest? mockTest, decimal marksObtained)
        {
            if (mockTest == null || mockTest.TotalMarks <= 0) return null;
            var percentage = (marksObtained / mockTest.TotalMarks) * 100;
            var scheme = await _gradingSchemeService.GetGradeForPercentageAsync(percentage);
            return scheme?.Grade;
        }

        private static string? DeriveGrade(decimal percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 85) return "A";
            if (percentage >= 80) return "B+";
            if (percentage >= 75) return "B";
            if (percentage >= 70) return "C+";
            if (percentage >= 60) return "C";
            if (percentage >= 50) return "D";
            return "F";
        }

        private static MockTestResultDto ToDto(MockTestResult r)
        {
            return new MockTestResultDto
            {
                Id = r.Id,
                MockTestId = r.MockTestId,
                MockTestTitle = r.MockTest?.Title,
                StudentId = r.StudentId,
                StudentName = r.Student?.User?.FullName,
                MarksObtained = r.MarksObtained,
                Grade = r.Grade,
                Remarks = r.Remarks
            };
        }
    }
}
