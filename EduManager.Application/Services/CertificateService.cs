using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class CertificateService : ICertificateService
    {
        private readonly IGenericRepository<Certificate> _certificateRepository;
        private readonly ILogger<CertificateService> _logger;

        public CertificateService(IGenericRepository<Certificate> certificateRepository, ILogger<CertificateService> logger)
        {
            _certificateRepository = certificateRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<CertificateDto>> GetAllAsync()
        {
            var certificates = await _certificateRepository.GetAllAsync(c => c.Student, c => c.Student.User);
            return certificates.OrderByDescending(c => c.IssueDate).Select(ToDto);
        }

        public async Task<IEnumerable<CertificateDto>> GetByStudentAsync(Guid studentId)
        {
            var certificates = await _certificateRepository.FindAsync(c => c.StudentId == studentId, c => c.Student, c => c.Student.User);
            return certificates.OrderByDescending(c => c.IssueDate).Select(ToDto);
        }

        public async Task AddAsync(CreateCertificateDto dto)
        {
            var entity = new Certificate
            {
                StudentId = dto.StudentId,
                CertificateType = dto.CertificateType,
                IssueDate = dto.IssueDate,
                CertificateNumber = dto.CertificateNumber,
                Description = dto.Description,
                FilePath = dto.FilePath
            };
            await _certificateRepository.AddAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _certificateRepository.GetByIdAsync(id);
            if (entity != null) await _certificateRepository.DeleteAsync(entity);
        }

        private static CertificateDto ToDto(Certificate c)
        {
            return new CertificateDto
            {
                Id = c.Id,
                StudentId = c.StudentId,
                StudentName = c.Student?.User?.FullName,
                CertificateType = c.CertificateType,
                IssueDate = c.IssueDate,
                CertificateNumber = c.CertificateNumber,
                Description = c.Description,
                FilePath = c.FilePath
            };
        }
    }
}
