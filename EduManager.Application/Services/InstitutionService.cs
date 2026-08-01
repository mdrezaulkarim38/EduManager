using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class InstitutionService : IInstitutionService
    {
        private readonly IGenericRepository<Institution> _institutionRepository;
        private readonly ILogger<InstitutionService> _logger;

        public InstitutionService(IGenericRepository<Institution> institutionRepository, ILogger<InstitutionService> logger)
        {
            _institutionRepository = institutionRepository;
            _logger = logger;
        }

        public async Task<InstitutionDto?> GetAsync()
        {
            var institutions = await _institutionRepository.GetAllAsync();
            var institution = institutions.FirstOrDefault();
            if (institution == null) return null;

            return ToDto(institution);
        }

        public async Task<InstitutionDto?> GetByIdAsync(Guid id)
        {
            var institution = await _institutionRepository.GetByIdAsync(id);
            if (institution == null) return null;

            return ToDto(institution);
        }

        public async Task<IEnumerable<InstitutionDto>> GetAllAsync()
        {
            var institutions = await _institutionRepository.GetAllAsync();
            return institutions.Select(ToDto);
        }

        public async Task SaveAsync(InstitutionDto dto)
        {
            var institutions = await _institutionRepository.GetAllAsync();
            var institution = institutions.FirstOrDefault();

            if (institution == null)
            {
                institution = new Institution();
                MapToEntity(dto, institution);
                await _institutionRepository.AddAsync(institution);
            }
            else
            {
                MapToEntity(dto, institution);
                await _institutionRepository.UpdateAsync(institution);
            }
        }

        public async Task CreateAsync(InstitutionDto dto)
        {
            var institution = new Institution();
            MapToEntity(dto, institution);
            await _institutionRepository.AddAsync(institution);
        }

        public async Task UpdateAsync(InstitutionDto dto)
        {
            var institution = await _institutionRepository.GetByIdAsync(dto.Id);
            if (institution == null) return;

            MapToEntity(dto, institution);
            await _institutionRepository.UpdateAsync(institution);
        }

        public async Task SetActiveAsync(Guid id, bool isActive)
        {
            var institution = await _institutionRepository.GetByIdAsync(id);
            if (institution == null) return;

            institution.IsActive = isActive;
            await _institutionRepository.UpdateAsync(institution);
        }

        private static InstitutionDto ToDto(Institution i)
        {
            return new InstitutionDto
            {
                Id = i.Id,
                Name = i.Name,
                Type = i.Type,
                Address = i.Address,
                Phone = i.Phone,
                Email = i.Email,
                Website = i.Website,
                LogoPath = i.LogoPath,
                EstablishedYear = i.EstablishedYear,
                CurrentAcademicYearId = i.CurrentAcademicYearId,
                CurrentAcademicYearName = i.CurrentAcademicYear?.Name,
                Tagline = i.Tagline,
                Description = i.Description
            };
        }

        private static void MapToEntity(InstitutionDto dto, Institution i)
        {
            i.Name = dto.Name;
            i.Type = dto.Type;
            i.Address = dto.Address;
            i.Phone = dto.Phone;
            i.Email = dto.Email;
            i.Website = dto.Website;
            i.LogoPath = dto.LogoPath;
            i.EstablishedYear = dto.EstablishedYear;
            i.CurrentAcademicYearId = dto.CurrentAcademicYearId;
            i.Tagline = dto.Tagline;
            i.Description = dto.Description;
        }
    }
}
