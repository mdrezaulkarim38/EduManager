using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class MockTestService : IMockTestService
    {
        private readonly IGenericRepository<MockTest> _mockTestRepository;
        private readonly ILogger<MockTestService> _logger;

        public MockTestService(IGenericRepository<MockTest> mockTestRepository, ILogger<MockTestService> logger)
        {
            _mockTestRepository = mockTestRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<MockTestDto>> GetAllAsync()
        {
            var tests = await _mockTestRepository.GetAllAsync(
                m => m.Batch,
                m => m.Subject,
                m => m.Results);
            return tests.OrderByDescending(m => m.TestDate).Select(ToDto);
        }

        public async Task<MockTestDto?> GetByIdAsync(Guid id)
        {
            var test = await _mockTestRepository.GetByIdAsync(id,
                m => m.Batch,
                m => m.Subject,
                m => m.Results);
            return test == null ? null : ToDto(test);
        }

        public async Task<IEnumerable<MockTestDto>> GetByBatchAsync(Guid batchId)
        {
            var tests = await _mockTestRepository.FindAsync(
                m => m.BatchId == batchId,
                m => m.Batch,
                m => m.Subject,
                m => m.Results);
            return tests.OrderByDescending(m => m.TestDate).Select(ToDto);
        }

        public async Task AddAsync(CreateMockTestDto dto)
        {
            var entity = new MockTest
            {
                BatchId = dto.BatchId,
                SubjectId = dto.SubjectId,
                Title = dto.Title,
                TestDate = dto.TestDate,
                TotalMarks = dto.TotalMarks,
                PassMarks = dto.PassMarks,
                Description = dto.Description
            };
            await _mockTestRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(MockTestDto dto)
        {
            var entity = await _mockTestRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.BatchId = dto.BatchId;
            entity.SubjectId = dto.SubjectId;
            entity.Title = dto.Title;
            entity.TestDate = dto.TestDate;
            entity.TotalMarks = dto.TotalMarks;
            entity.PassMarks = dto.PassMarks;
            entity.Description = dto.Description;
            await _mockTestRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _mockTestRepository.GetByIdAsync(id);
            if (entity != null) await _mockTestRepository.DeleteAsync(entity);
        }

        private static MockTestDto ToDto(MockTest m)
        {
            return new MockTestDto
            {
                Id = m.Id,
                BatchId = m.BatchId,
                BatchName = m.Batch?.Name,
                SubjectId = m.SubjectId,
                SubjectName = m.Subject?.Name,
                Title = m.Title,
                TestDate = m.TestDate,
                TotalMarks = m.TotalMarks,
                PassMarks = m.PassMarks,
                Description = m.Description,
                ResultCount = m.Results?.Count ?? 0
            };
        }
    }
}
