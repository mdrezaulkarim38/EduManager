using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class SystemSettingService : ISystemSettingService
    {
        private readonly IGenericRepository<SystemSetting> _settingRepository;
        private readonly ILogger<SystemSettingService> _logger;

        public SystemSettingService(IGenericRepository<SystemSetting> settingRepository, ILogger<SystemSettingService> logger)
        {
            _settingRepository = settingRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<SystemSettingDto>> GetAllAsync()
        {
            var settings = await _settingRepository.GetAllAsync();
            return settings.OrderBy(s => s.Category).ThenBy(s => s.Key).Select(ToDto);
        }

        public async Task<string?> GetValueAsync(string key)
        {
            var settings = await _settingRepository.FindAsync(s => s.Key == key);
            return settings.FirstOrDefault()?.Value;
        }

        public async Task SaveAsync(SaveSystemSettingDto dto)
        {
            var settings = await _settingRepository.FindAsync(s => s.Key == dto.Key);
            var setting = settings.FirstOrDefault();

            if (setting == null)
            {
                setting = new SystemSetting
                {
                    Key = dto.Key,
                    Value = dto.Value,
                    Description = dto.Description,
                    Category = dto.Category
                };
                await _settingRepository.AddAsync(setting);
            }
            else
            {
                setting.Value = dto.Value;
                setting.Description = dto.Description;
                setting.Category = dto.Category;
                await _settingRepository.UpdateAsync(setting);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _settingRepository.GetByIdAsync(id);
            if (entity != null) await _settingRepository.DeleteAsync(entity);
        }

        private static SystemSettingDto ToDto(SystemSetting s)
        {
            return new SystemSettingDto
            {
                Id = s.Id,
                Key = s.Key,
                Value = s.Value,
                Description = s.Description,
                Category = s.Category
            };
        }
    }
}
