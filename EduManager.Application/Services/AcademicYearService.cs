using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class AcademicYearService : IAcademicYearService
    {
        private readonly IGenericRepository<AcademicYear> _academicYearRepository;
        private readonly ILogger<AcademicYearService> _logger;

        public AcademicYearService(IGenericRepository<AcademicYear> academicYearRepository, ILogger<AcademicYearService> logger)
        {
            _academicYearRepository = academicYearRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AcademicYearDto>> GetAllAsync()
        {
            var years = await _academicYearRepository.GetAllAsync();
            return years.OrderByDescending(y => y.StartDate).Select(ToDto);
        }

        public async Task<AcademicYearDto?> GetByIdAsync(Guid id)
        {
            var year = await _academicYearRepository.GetByIdAsync(id);
            return year == null ? null : ToDto(year);
        }

        public async Task<AcademicYearDto?> GetCurrentAsync()
        {
            var years = await _academicYearRepository.FindAsync(y => y.IsCurrent);
            var current = years.FirstOrDefault();
            return current == null ? null : ToDto(current);
        }

        public async Task AddAsync(AcademicYearDto dto)
        {
            var year = new AcademicYear();
            MapToEntity(dto, year);

            if (year.IsCurrent)
            {
                await ClearCurrentFlagAsync();
            }

            await _academicYearRepository.AddAsync(year);
        }

        public async Task UpdateAsync(AcademicYearDto dto)
        {
            var year = await _academicYearRepository.GetByIdAsync(dto.Id);
            if (year == null) return;

            MapToEntity(dto, year);

            if (year.IsCurrent)
            {
                await ClearCurrentFlagAsync();
            }

            await _academicYearRepository.UpdateAsync(year);
        }

        public async Task DeleteAsync(Guid id)
        {
            var year = await _academicYearRepository.GetByIdAsync(id);
            if (year != null) await _academicYearRepository.DeleteAsync(year);
        }

        public async Task SetCurrentAsync(Guid id)
        {
            await ClearCurrentFlagAsync();

            var year = await _academicYearRepository.GetByIdAsync(id);
            if (year != null)
            {
                year.IsCurrent = true;
                await _academicYearRepository.UpdateAsync(year);
            }
        }

        private async Task ClearCurrentFlagAsync()
        {
            var years = await _academicYearRepository.GetAllAsync();
            foreach (var year in years.Where(y => y.IsCurrent))
            {
                year.IsCurrent = false;
                await _academicYearRepository.UpdateAsync(year);
            }
        }

        private static AcademicYearDto ToDto(AcademicYear y)
        {
            return new AcademicYearDto
            {
                Id = y.Id,
                Name = y.Name,
                StartDate = y.StartDate,
                EndDate = y.EndDate,
                IsCurrent = y.IsCurrent,
                Description = y.Description
            };
        }

        private static void MapToEntity(AcademicYearDto dto, AcademicYear y)
        {
            y.Name = dto.Name;
            y.StartDate = dto.StartDate;
            y.EndDate = dto.EndDate;
            y.IsCurrent = dto.IsCurrent;
            y.Description = dto.Description;
        }
    }
}
