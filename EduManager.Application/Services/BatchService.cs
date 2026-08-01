using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class BatchService : IBatchService
    {
        private readonly IGenericRepository<Batch> _batchRepository;
        private readonly ILogger<BatchService> _logger;

        public BatchService(IGenericRepository<Batch> batchRepository, ILogger<BatchService> logger)
        {
            _batchRepository = batchRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<BatchDto>> GetAllAsync()
        {
            var batches = await _batchRepository.GetAllAsync(
                b => b.Teacher,
                b => b.Teacher!.User,
                b => b.Subject,
                b => b.AcademicYear);
            return batches.OrderBy(b => b.Name).Select(ToDto);
        }

        public async Task<BatchDto?> GetByIdAsync(Guid id)
        {
            var batch = await _batchRepository.GetByIdAsync(id,
                b => b.Teacher,
                b => b.Teacher!.User,
                b => b.Subject,
                b => b.AcademicYear);
            return batch == null ? null : ToDto(batch);
        }

        public async Task AddAsync(CreateBatchDto dto)
        {
            var entity = new Batch
            {
                Name = dto.Name,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Room = dto.Room,
                Capacity = dto.Capacity,
                TeacherId = dto.TeacherId,
                SubjectId = dto.SubjectId,
                AcademicYearId = dto.AcademicYearId
            };
            await _batchRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(BatchDto dto)
        {
            var entity = await _batchRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Name = dto.Name;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.Room = dto.Room;
            entity.Capacity = dto.Capacity;
            entity.TeacherId = dto.TeacherId;
            entity.SubjectId = dto.SubjectId;
            entity.AcademicYearId = dto.AcademicYearId;
            await _batchRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _batchRepository.GetByIdAsync(id);
            if (entity != null) await _batchRepository.DeleteAsync(entity);
        }

        private static BatchDto ToDto(Batch b)
        {
            return new BatchDto
            {
                Id = b.Id,
                Name = b.Name,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Room = b.Room,
                Capacity = b.Capacity,
                TeacherId = b.TeacherId,
                TeacherName = b.Teacher?.User?.FullName,
                SubjectId = b.SubjectId,
                SubjectName = b.Subject?.Name,
                AcademicYearId = b.AcademicYearId,
                AcademicYearName = b.AcademicYear?.Name
            };
        }
    }
}
