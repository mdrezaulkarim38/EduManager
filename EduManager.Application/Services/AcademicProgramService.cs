using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class AcademicProgramService : IAcademicProgramService
    {
        private readonly IGenericRepository<AcademicProgram> _programRepository;
        private readonly ILogger<AcademicProgramService> _logger;

        public AcademicProgramService(IGenericRepository<AcademicProgram> programRepository, ILogger<AcademicProgramService> logger)
        {
            _programRepository = programRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AcademicProgramDto>> GetAllAsync()
        {
            var programs = await _programRepository.GetAllAsync(p => p.Department);
            return programs.Select(ToDto);
        }

        public async Task<AcademicProgramDto?> GetByIdAsync(Guid id)
        {
            var p = await _programRepository.GetByIdAsync(id, p => p.Department);
            return p == null ? null : ToDto(p);
        }

        public async Task AddAsync(AcademicProgramDto dto)
        {
            var entity = new AcademicProgram();
            MapToEntity(dto, entity);
            await _programRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(AcademicProgramDto dto)
        {
            var entity = await _programRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;
            MapToEntity(dto, entity);
            await _programRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _programRepository.GetByIdAsync(id);
            if (entity != null) await _programRepository.DeleteAsync(entity);
        }

        private static AcademicProgramDto ToDto(AcademicProgram p)
        {
            return new AcademicProgramDto
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                DegreeType = p.DegreeType,
                DurationYears = p.DurationYears,
                TotalCredits = p.TotalCredits,
                DepartmentId = p.DepartmentId,
                DepartmentName = p.Department?.Name,
                Description = p.Description
            };
        }

        private static void MapToEntity(AcademicProgramDto dto, AcademicProgram p)
        {
            p.Name = dto.Name;
            p.Code = dto.Code;
            p.DegreeType = dto.DegreeType;
            p.DurationYears = dto.DurationYears;
            p.TotalCredits = dto.TotalCredits;
            p.DepartmentId = dto.DepartmentId;
            p.Description = dto.Description;
        }
    }
}
