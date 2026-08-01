using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IGenericRepository<Teacher> _teacherRepository;
        private readonly ILogger<TeacherService> _logger;

        public TeacherService(IGenericRepository<Teacher> teacherRepository, ILogger<TeacherService> logger)
        {
            _teacherRepository = teacherRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TeacherDto>> GetAllAsync()
        {
            var teachers = await _teacherRepository.GetAllAsync(t => t.User);
            return teachers.Select(t => new TeacherDto
            {
                Id = t.Id,
                UserId = t.UserId,
                FullName = t.User?.FullName,
                Email = t.User?.Email,
                Qualification = t.Qualification,
                HireDate = t.HireDate
            });
        }

        public async Task<TeacherDto?> GetByUserIdAsync(Guid userId)
        {
            var teachers = await _teacherRepository.FindAsync(t => t.UserId == userId, t => t.User);
            var teacher = teachers.FirstOrDefault();
            if (teacher == null) return null;

            return new TeacherDto
            {
                Id = teacher.Id,
                UserId = teacher.UserId,
                FullName = teacher.User?.FullName,
                Email = teacher.User?.Email,
                Qualification = teacher.Qualification,
                HireDate = teacher.HireDate
            };
        }
    }
}
