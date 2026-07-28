using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class ClassService : IClassService
    {
        private readonly IGenericRepository<SchoolClass> _classRepository;
        private readonly ILogger<ClassService> _logger;

        public ClassService(IGenericRepository<SchoolClass> classRepository, ILogger<ClassService> logger)
        {
            _classRepository = classRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ClassDto>> GetAllAsync()
        {
            var classes = await _classRepository.GetAllAsync();
            return classes.Select(c => new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                Section = c.Section,
                Description = c.Description,
                StudentCount = c.Students?.Count ?? 0
            });
        }

        public async Task<ClassDto?> GetByIdAsync(Guid id)
        {
            var c = await _classRepository.GetByIdAsync(id);
            if (c == null) return null;

            return new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                Section = c.Section,
                Description = c.Description,
                StudentCount = c.Students?.Count ?? 0
            };
        }

        public async Task AddAsync(ClassDto classDto)
        {
            var cls = new SchoolClass
            {
                Name = classDto.Name,
                Section = classDto.Section,
                Description = classDto.Description
            };
            await _classRepository.AddAsync(cls);
        }

        public async Task UpdateAsync(ClassDto classDto)
        {
            var cls = await _classRepository.GetByIdAsync(classDto.Id);
            if (cls != null)
            {
                cls.Name = classDto.Name;
                cls.Section = classDto.Section;
                cls.Description = classDto.Description;
                await _classRepository.UpdateAsync(cls);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var cls = await _classRepository.GetByIdAsync(id);
            if (cls != null) await _classRepository.DeleteAsync(cls);
        }
    }
}
