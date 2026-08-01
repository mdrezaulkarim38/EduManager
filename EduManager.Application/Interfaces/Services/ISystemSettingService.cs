using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ISystemSettingService
    {
        Task<IEnumerable<SystemSettingDto>> GetAllAsync();
        Task<string?> GetValueAsync(string key);
        Task SaveAsync(SaveSystemSettingDto dto);
        Task DeleteAsync(Guid id);
    }
}
