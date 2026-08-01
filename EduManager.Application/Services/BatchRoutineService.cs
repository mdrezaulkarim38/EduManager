using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class BatchRoutineService : IBatchRoutineService
    {
        private readonly IGenericRepository<BatchRoutine> _routineRepository;
        private readonly ILogger<BatchRoutineService> _logger;

        public BatchRoutineService(IGenericRepository<BatchRoutine> routineRepository, ILogger<BatchRoutineService> logger)
        {
            _routineRepository = routineRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<BatchRoutineDto>> GetAllAsync()
        {
            var routines = await _routineRepository.GetAllAsync(
                r => r.Batch,
                r => r.Subject,
                r => r.Teacher,
                r => r.Teacher!.User);
            return routines.OrderBy(r => r.Batch?.Name).ThenBy(r => r.DayOfWeek).ThenBy(r => r.PeriodNumber).Select(ToDto);
        }

        public async Task<IEnumerable<BatchRoutineDto>> GetByBatchAsync(Guid batchId)
        {
            var routines = await _routineRepository.FindAsync(
                r => r.BatchId == batchId,
                r => r.Batch,
                r => r.Subject,
                r => r.Teacher,
                r => r.Teacher!.User);
            return routines.OrderBy(r => r.DayOfWeek).ThenBy(r => r.PeriodNumber).Select(ToDto);
        }

        public async Task AddAsync(CreateBatchRoutineDto dto)
        {
            var entity = new BatchRoutine
            {
                BatchId = dto.BatchId,
                DayOfWeek = dto.DayOfWeek,
                PeriodNumber = dto.PeriodNumber,
                SubjectId = dto.SubjectId,
                TeacherId = dto.TeacherId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                RoomNumber = dto.RoomNumber
            };
            await _routineRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(BatchRoutineDto dto)
        {
            var entity = await _routineRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.BatchId = dto.BatchId;
            entity.DayOfWeek = dto.DayOfWeek;
            entity.PeriodNumber = dto.PeriodNumber;
            entity.SubjectId = dto.SubjectId;
            entity.TeacherId = dto.TeacherId;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.RoomNumber = dto.RoomNumber;
            await _routineRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _routineRepository.GetByIdAsync(id);
            if (entity != null) await _routineRepository.DeleteAsync(entity);
        }

        private static BatchRoutineDto ToDto(BatchRoutine r)
        {
            return new BatchRoutineDto
            {
                Id = r.Id,
                BatchId = r.BatchId,
                BatchName = r.Batch?.Name,
                DayOfWeek = r.DayOfWeek,
                PeriodNumber = r.PeriodNumber,
                SubjectId = r.SubjectId,
                SubjectName = r.Subject?.Name,
                TeacherId = r.TeacherId,
                TeacherName = r.Teacher?.User?.FullName,
                StartTime = r.StartTime,
                EndTime = r.EndTime,
                RoomNumber = r.RoomNumber
            };
        }
    }
}
