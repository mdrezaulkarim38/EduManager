using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IGenericRepository<Enrollment> _enrollmentRepository;
        private readonly ILogger<EnrollmentService> _logger;

        public EnrollmentService(IGenericRepository<Enrollment> enrollmentRepository, ILogger<EnrollmentService> logger)
        {
            _enrollmentRepository = enrollmentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllAsync(
                e => e.Student,
                e => e.Student.User,
                e => e.Program,
                e => e.AcademicYear);
            return enrollments.Select(ToDto);
        }

        public async Task<EnrollmentDto?> GetByIdAsync(Guid id)
        {
            var e = await _enrollmentRepository.GetByIdAsync(id,
                e => e.Student,
                e => e.Student.User,
                e => e.Program,
                e => e.AcademicYear);
            return e == null ? null : ToDto(e);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetByStudentAsync(Guid studentId)
        {
            var enrollments = await _enrollmentRepository.FindAsync(
                e => e.StudentId == studentId,
                e => e.Student,
                e => e.Student.User,
                e => e.Program,
                e => e.AcademicYear);
            return enrollments.Select(ToDto);
        }

        public async Task AddAsync(CreateEnrollmentDto dto)
        {
            var entity = new Enrollment
            {
                StudentId = dto.StudentId,
                ProgramId = dto.ProgramId,
                AcademicYearId = dto.AcademicYearId,
                EnrollmentDate = dto.EnrollmentDate,
                Status = dto.Status,
                Remarks = dto.Remarks
            };
            await _enrollmentRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(EnrollmentDto dto)
        {
            var entity = await _enrollmentRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.StudentId = dto.StudentId;
            entity.ProgramId = dto.ProgramId;
            entity.AcademicYearId = dto.AcademicYearId;
            entity.EnrollmentDate = dto.EnrollmentDate;
            entity.Status = dto.Status;
            entity.Remarks = dto.Remarks;
            await _enrollmentRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _enrollmentRepository.GetByIdAsync(id);
            if (entity != null) await _enrollmentRepository.DeleteAsync(entity);
        }

        private static EnrollmentDto ToDto(Enrollment e)
        {
            return new EnrollmentDto
            {
                Id = e.Id,
                StudentId = e.StudentId,
                StudentName = e.Student?.User?.FullName,
                ProgramId = e.ProgramId,
                ProgramName = e.Program?.Name,
                AcademicYearId = e.AcademicYearId,
                AcademicYearName = e.AcademicYear?.Name,
                EnrollmentDate = e.EnrollmentDate,
                Status = e.Status,
                Remarks = e.Remarks,
                CourseCount = e.CourseEnrollments?.Count ?? 0
            };
        }
    }
}
