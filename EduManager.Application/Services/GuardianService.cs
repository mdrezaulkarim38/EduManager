using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class GuardianService : IGuardianService
    {
        private readonly IGenericRepository<Guardian> _guardianRepository;
        private readonly ILogger<GuardianService> _logger;

        public GuardianService(IGenericRepository<Guardian> guardianRepository, ILogger<GuardianService> logger)
        {
            _guardianRepository = guardianRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<GuardianDto>> GetAllAsync()
        {
            var guardians = await _guardianRepository.GetAllAsync(g => g.Student, g => g.Student.User);
            return guardians.Select(ToDto);
        }

        public async Task<IEnumerable<GuardianDto>> GetByStudentAsync(Guid studentId)
        {
            var guardians = await _guardianRepository.FindAsync(g => g.StudentId == studentId, g => g.Student, g => g.Student.User);
            return guardians.Select(ToDto);
        }

        public async Task AddAsync(GuardianDto dto)
        {
            var entity = new Guardian
            {
                StudentId = dto.StudentId,
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                Relation = dto.Relation,
                Occupation = dto.Occupation,
                Address = dto.Address,
                IsPrimary = dto.IsPrimary
            };

            if (entity.IsPrimary)
            {
                await ClearPrimaryAsync(entity.StudentId);
            }

            await _guardianRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(GuardianDto dto)
        {
            var entity = await _guardianRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Name = dto.Name;
            entity.Phone = dto.Phone;
            entity.Email = dto.Email;
            entity.Relation = dto.Relation;
            entity.Occupation = dto.Occupation;
            entity.Address = dto.Address;
            entity.IsPrimary = dto.IsPrimary;

            if (entity.IsPrimary)
            {
                await ClearPrimaryAsync(entity.StudentId);
            }

            await _guardianRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _guardianRepository.GetByIdAsync(id);
            if (entity != null) await _guardianRepository.DeleteAsync(entity);
        }

        private async Task ClearPrimaryAsync(Guid studentId)
        {
            var guardians = await _guardianRepository.FindAsync(g => g.StudentId == studentId && g.IsPrimary);
            foreach (var g in guardians)
            {
                g.IsPrimary = false;
                await _guardianRepository.UpdateAsync(g);
            }
        }

        private static GuardianDto ToDto(Guardian g)
        {
            return new GuardianDto
            {
                Id = g.Id,
                StudentId = g.StudentId,
                StudentName = g.Student?.User?.FullName,
                Name = g.Name,
                Phone = g.Phone,
                Email = g.Email,
                Relation = g.Relation,
                Occupation = g.Occupation,
                Address = g.Address,
                IsPrimary = g.IsPrimary
            };
        }
    }
}
