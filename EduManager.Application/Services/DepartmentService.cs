using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly ILogger<DepartmentService> _logger;

        public DepartmentService(IGenericRepository<Department> departmentRepository, ILogger<DepartmentService> logger)
        {
            _departmentRepository = departmentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var departments = await _departmentRepository.GetAllAsync(d => d.HeadOfDepartment);
            return departments.Select(ToDto);
        }

        public async Task<DepartmentDto?> GetByIdAsync(Guid id)
        {
            var d = await _departmentRepository.GetByIdAsync(id, d => d.HeadOfDepartment);
            return d == null ? null : ToDto(d);
        }

        public async Task AddAsync(DepartmentDto dto)
        {
            var entity = new Department();
            MapToEntity(dto, entity);
            await _departmentRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(DepartmentDto dto)
        {
            var entity = await _departmentRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;
            MapToEntity(dto, entity);
            await _departmentRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _departmentRepository.GetByIdAsync(id);
            if (entity != null) await _departmentRepository.DeleteAsync(entity);
        }

        private static DepartmentDto ToDto(Department d)
        {
            return new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                Description = d.Description,
                HeadOfDepartmentId = d.HeadOfDepartmentId,
                HeadOfDepartmentName = d.HeadOfDepartment?.User?.FullName
            };
        }

        private static void MapToEntity(DepartmentDto dto, Department d)
        {
            d.Name = dto.Name;
            d.Code = dto.Code;
            d.Description = dto.Description;
            d.HeadOfDepartmentId = dto.HeadOfDepartmentId;
        }
    }
}
