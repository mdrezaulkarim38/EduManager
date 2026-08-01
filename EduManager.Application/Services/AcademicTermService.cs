using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class AcademicTermService : IAcademicTermService
    {
        private readonly IGenericRepository<AcademicTerm> _termRepository;
        private readonly ILogger<AcademicTermService> _logger;

        public AcademicTermService(IGenericRepository<AcademicTerm> termRepository, ILogger<AcademicTermService> logger)
        {
            _termRepository = termRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AcademicTermDto>> GetAllAsync()
        {
            var terms = await _termRepository.GetAllAsync(t => t.AcademicYear);
            return terms.OrderByDescending(t => t.StartDate).Select(ToDto);
        }

        public async Task<AcademicTermDto?> GetByIdAsync(Guid id)
        {
            var t = await _termRepository.GetByIdAsync(id, t => t.AcademicYear);
            return t == null ? null : ToDto(t);
        }

        public async Task<AcademicTermDto?> GetCurrentAsync()
        {
            var terms = await _termRepository.FindAsync(t => t.IsCurrent, t => t.AcademicYear);
            var current = terms.FirstOrDefault();
            return current == null ? null : ToDto(current);
        }

        public async Task AddAsync(AcademicTermDto dto)
        {
            var entity = new AcademicTerm();
            MapToEntity(dto, entity);

            if (entity.IsCurrent) await ClearCurrentFlagAsync();

            await _termRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(AcademicTermDto dto)
        {
            var entity = await _termRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            MapToEntity(dto, entity);
            if (entity.IsCurrent) await ClearCurrentFlagAsync();

            await _termRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _termRepository.GetByIdAsync(id);
            if (entity != null) await _termRepository.DeleteAsync(entity);
        }

        public async Task SetCurrentAsync(Guid id)
        {
            await ClearCurrentFlagAsync();

            var entity = await _termRepository.GetByIdAsync(id);
            if (entity != null)
            {
                entity.IsCurrent = true;
                await _termRepository.UpdateAsync(entity);
            }
        }

        private async Task ClearCurrentFlagAsync()
        {
            var terms = await _termRepository.GetAllAsync();
            foreach (var term in terms.Where(t => t.IsCurrent))
            {
                term.IsCurrent = false;
                await _termRepository.UpdateAsync(term);
            }
        }

        private static AcademicTermDto ToDto(AcademicTerm t)
        {
            return new AcademicTermDto
            {
                Id = t.Id,
                Name = t.Name,
                AcademicYearId = t.AcademicYearId,
                AcademicYearName = t.AcademicYear?.Name,
                TermType = t.TermType,
                TermNumber = t.TermNumber,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                IsCurrent = t.IsCurrent,
                Description = t.Description
            };
        }

        private static void MapToEntity(AcademicTermDto dto, AcademicTerm t)
        {
            t.Name = dto.Name;
            t.AcademicYearId = dto.AcademicYearId;
            t.TermType = dto.TermType;
            t.TermNumber = dto.TermNumber;
            t.StartDate = dto.StartDate;
            t.EndDate = dto.EndDate;
            t.IsCurrent = dto.IsCurrent;
            t.Description = dto.Description;
        }
    }
}
