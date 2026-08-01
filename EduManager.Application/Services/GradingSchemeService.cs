using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class GradingSchemeService : IGradingSchemeService
    {
        private readonly IGenericRepository<GradingScheme> _gradingSchemeRepository;
        private readonly ILogger<GradingSchemeService> _logger;

        public GradingSchemeService(IGenericRepository<GradingScheme> gradingSchemeRepository, ILogger<GradingSchemeService> logger)
        {
            _gradingSchemeRepository = gradingSchemeRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<GradingSchemeDto>> GetAllAsync()
        {
            var schemes = await _gradingSchemeRepository.GetAllAsync();
            return schemes.OrderByDescending(s => s.GradePoint).Select(ToDto);
        }

        public async Task<GradingSchemeDto?> GetByIdAsync(Guid id)
        {
            var scheme = await _gradingSchemeRepository.GetByIdAsync(id);
            return scheme == null ? null : ToDto(scheme);
        }

        public async Task<GradingSchemeDto?> GetGradeForPercentageAsync(decimal percentage)
        {
            var schemes = await _gradingSchemeRepository.GetAllAsync();
            var scheme = schemes
                .Where(s => percentage >= s.MinPercentage && percentage <= s.MaxPercentage)
                .OrderByDescending(s => s.GradePoint)
                .FirstOrDefault();
            return scheme == null ? null : ToDto(scheme);
        }

        public async Task AddAsync(GradingSchemeDto dto)
        {
            var entity = new GradingScheme();
            MapToEntity(dto, entity);
            await _gradingSchemeRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(GradingSchemeDto dto)
        {
            var entity = await _gradingSchemeRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;
            MapToEntity(dto, entity);
            await _gradingSchemeRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _gradingSchemeRepository.GetByIdAsync(id);
            if (entity != null) await _gradingSchemeRepository.DeleteAsync(entity);
        }

        private static GradingSchemeDto ToDto(GradingScheme s)
        {
            return new GradingSchemeDto
            {
                Id = s.Id,
                Grade = s.Grade,
                GradePoint = s.GradePoint,
                MinPercentage = s.MinPercentage,
                MaxPercentage = s.MaxPercentage,
                Description = s.Description
            };
        }

        private static void MapToEntity(GradingSchemeDto dto, GradingScheme s)
        {
            s.Grade = dto.Grade;
            s.GradePoint = dto.GradePoint;
            s.MinPercentage = dto.MinPercentage;
            s.MaxPercentage = dto.MaxPercentage;
            s.Description = dto.Description;
        }
    }
}
