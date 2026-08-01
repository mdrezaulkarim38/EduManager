using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly IGenericRepository<Course> _courseRepository;
        private readonly ILogger<CourseService> _logger;

        public CourseService(IGenericRepository<Course> courseRepository, ILogger<CourseService> logger)
        {
            _courseRepository = courseRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _courseRepository.GetAllAsync(c => c.Department, c => c.Program);
            return courses.Select(ToDto);
        }

        public async Task<CourseDto?> GetByIdAsync(Guid id)
        {
            var c = await _courseRepository.GetByIdAsync(id, c => c.Department, c => c.Program);
            return c == null ? null : ToDto(c);
        }

        public async Task<IEnumerable<CourseDto>> GetByProgramAsync(Guid programId)
        {
            var courses = await _courseRepository.FindAsync(c => c.ProgramId == programId, c => c.Department, c => c.Program);
            return courses.Select(ToDto);
        }

        public async Task AddAsync(CourseDto dto)
        {
            var entity = new Course();
            MapToEntity(dto, entity);
            await _courseRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(CourseDto dto)
        {
            var entity = await _courseRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;
            MapToEntity(dto, entity);
            await _courseRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _courseRepository.GetByIdAsync(id);
            if (entity != null) await _courseRepository.DeleteAsync(entity);
        }

        private static CourseDto ToDto(Course c)
        {
            return new CourseDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                CreditHours = c.CreditHours,
                DepartmentId = c.DepartmentId,
                DepartmentName = c.Department?.Name,
                ProgramId = c.ProgramId,
                ProgramName = c.Program?.Name,
                Year = c.Year,
                Semester = c.Semester,
                Description = c.Description
            };
        }

        private static void MapToEntity(CourseDto dto, Course c)
        {
            c.Code = dto.Code;
            c.Name = dto.Name;
            c.CreditHours = dto.CreditHours;
            c.DepartmentId = dto.DepartmentId;
            c.ProgramId = dto.ProgramId;
            c.Year = dto.Year;
            c.Semester = dto.Semester;
            c.Description = dto.Description;
        }
    }
}
