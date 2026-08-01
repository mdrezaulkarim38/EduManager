using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using EduManager.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class CourseEnrollmentService : ICourseEnrollmentService
    {
        private readonly IGenericRepository<CourseEnrollment> _courseEnrollmentRepository;
        private readonly ILogger<CourseEnrollmentService> _logger;

        public CourseEnrollmentService(IGenericRepository<CourseEnrollment> courseEnrollmentRepository, ILogger<CourseEnrollmentService> logger)
        {
            _courseEnrollmentRepository = courseEnrollmentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<CourseEnrollmentDto>> GetAllAsync()
        {
            var records = await _courseEnrollmentRepository.GetAllAsync(
                r => r.Enrollment,
                r => r.Enrollment.Student,
                r => r.Enrollment.Student.User,
                r => r.Course,
                r => r.AcademicTerm);
            return records.Select(ToDto);
        }

        public async Task<IEnumerable<CourseEnrollmentDto>> GetByEnrollmentAsync(Guid enrollmentId)
        {
            var records = await _courseEnrollmentRepository.FindAsync(
                r => r.EnrollmentId == enrollmentId,
                r => r.Enrollment,
                r => r.Enrollment.Student,
                r => r.Enrollment.Student.User,
                r => r.Course,
                r => r.AcademicTerm);
            return records.Select(ToDto);
        }

        public async Task<IEnumerable<CourseEnrollmentDto>> GetByTermAsync(Guid academicTermId)
        {
            var records = await _courseEnrollmentRepository.FindAsync(
                r => r.AcademicTermId == academicTermId,
                r => r.Enrollment,
                r => r.Enrollment.Student,
                r => r.Enrollment.Student.User,
                r => r.Course,
                r => r.AcademicTerm);
            return records.Select(ToDto);
        }

        public async Task AddAsync(CreateCourseEnrollmentDto dto)
        {
            var entity = new CourseEnrollment
            {
                EnrollmentId = dto.EnrollmentId,
                CourseId = dto.CourseId,
                AcademicTermId = dto.AcademicTermId,
                Status = dto.Status
            };
            await _courseEnrollmentRepository.AddAsync(entity);
        }

        public async Task UpdateStatusAsync(Guid id, EnrollmentStatus status)
        {
            var entity = await _courseEnrollmentRepository.GetByIdAsync(id);
            if (entity == null) return;
            entity.Status = status;
            await _courseEnrollmentRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _courseEnrollmentRepository.GetByIdAsync(id);
            if (entity != null) await _courseEnrollmentRepository.DeleteAsync(entity);
        }

        private static CourseEnrollmentDto ToDto(CourseEnrollment r)
        {
            return new CourseEnrollmentDto
            {
                Id = r.Id,
                EnrollmentId = r.EnrollmentId,
                StudentId = r.Enrollment?.StudentId ?? Guid.Empty,
                StudentName = r.Enrollment?.Student?.User?.FullName,
                CourseId = r.CourseId,
                CourseName = r.Course?.Name,
                CourseCode = r.Course?.Code,
                CreditHours = r.Course?.CreditHours ?? 0,
                AcademicTermId = r.AcademicTermId,
                TermName = r.AcademicTerm?.Name,
                Status = r.Status
            };
        }
    }
}
