using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ICertificateService
    {
        Task<IEnumerable<CertificateDto>> GetAllAsync();
        Task<IEnumerable<CertificateDto>> GetByStudentAsync(Guid studentId);
        Task AddAsync(CreateCertificateDto dto);
        Task DeleteAsync(Guid id);
    }
}
