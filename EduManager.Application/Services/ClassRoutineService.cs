using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class ClassRoutineService : IClassRoutineService
    {
        private readonly IGenericRepository<ClassRoutine> _routineRepository;
        private readonly ILogger<ClassRoutineService> _logger;

        public ClassRoutineService(IGenericRepository<ClassRoutine> routineRepository, ILogger<ClassRoutineService> logger)
        {
            _routineRepository = routineRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ClassRoutineDto>> GetAllAsync()
        {
            var routines = await _routineRepository.GetAllAsync(
                r => r.Class, r => r.Subject, r => r.Teacher, r => r.Teacher!.User);
            return routines.Select(ToDto);
        }

        public async Task<IEnumerable<ClassRoutineDto>> GetByClassAsync(Guid classId)
        {
            var routines = await _routineRepository.FindAsync(
                r => r.ClassId == classId, r => r.Class, r => r.Subject, r => r.Teacher, r => r.Teacher!.User);
            return routines.OrderBy(r => r.DayOfWeek).ThenBy(r => r.PeriodNumber).Select(ToDto);
        }

        public async Task<IEnumerable<ClassRoutineDto>> GetByDayAsync(string dayOfWeek)
        {
            var routines = await _routineRepository.FindAsync(
                r => r.DayOfWeek == dayOfWeek, r => r.Class, r => r.Subject, r => r.Teacher, r => r.Teacher!.User);
            return routines.OrderBy(r => r.PeriodNumber).Select(ToDto);
        }

        public async Task AddAsync(CreateClassRoutineDto dto)
        {
            var entity = new ClassRoutine
            {
                ClassId = dto.ClassId,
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

        public async Task UpdateAsync(ClassRoutineDto dto)
        {
            var entity = await _routineRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.ClassId = dto.ClassId;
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

        private static ClassRoutineDto ToDto(ClassRoutine r)
        {
            return new ClassRoutineDto
            {
                Id = r.Id,
                ClassId = r.ClassId,
                ClassName = r.Class?.Name,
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
