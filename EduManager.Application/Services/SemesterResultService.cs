using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class SemesterResultService : ISemesterResultService
    {
        private readonly IGenericRepository<SemesterResult> _resultRepository;
        private readonly IGenericRepository<Enrollment> _enrollmentRepository;
        private readonly IGenericRepository<Course> _courseRepository;
        private readonly IGradingSchemeService _gradingSchemeService;
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<SemesterResultService> _logger;

        public SemesterResultService(
            IGenericRepository<SemesterResult> resultRepository,
            IGenericRepository<Enrollment> enrollmentRepository,
            IGenericRepository<Course> courseRepository,
            IGradingSchemeService gradingSchemeService,
            IStudentRepository studentRepository,
            ILogger<SemesterResultService> logger)
        {
            _resultRepository = resultRepository;
            _enrollmentRepository = enrollmentRepository;
            _courseRepository = courseRepository;
            _gradingSchemeService = gradingSchemeService;
            _studentRepository = studentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<SemesterResultDto>> GetAllAsync()
        {
            var results = await _resultRepository.GetAllAsync(
                r => r.Student,
                r => r.Student.User,
                r => r.Course,
                r => r.AcademicTerm);
            return results.Select(ToDto);
        }

        public async Task<IEnumerable<SemesterResultDto>> GetByStudentAsync(Guid studentId)
        {
            var results = await _resultRepository.FindAsync(
                r => r.StudentId == studentId,
                r => r.Student,
                r => r.Student.User,
                r => r.Course,
                r => r.AcademicTerm);
            return results.OrderBy(r => r.AcademicTerm?.TermNumber).Select(ToDto);
        }

        public async Task<IEnumerable<SemesterResultDto>> GetByTermAsync(Guid academicTermId)
        {
            var results = await _resultRepository.FindAsync(
                r => r.AcademicTermId == academicTermId,
                r => r.Student,
                r => r.Student.User,
                r => r.Course,
                r => r.AcademicTerm);
            return results.Select(ToDto);
        }

        public async Task AddAsync(CreateSemesterResultDto dto)
        {
            var existing = await _resultRepository.FindAsync(
                r => r.StudentId == dto.StudentId && r.CourseId == dto.CourseId && r.AcademicTermId == dto.AcademicTermId);
            if (existing.Any()) return;

            var course = await _courseRepository.GetByIdAsync(dto.CourseId);
            var scheme = await _gradingSchemeService.GetGradeForPercentageAsync(dto.MarksObtained);

            var entity = new SemesterResult
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                AcademicTermId = dto.AcademicTermId,
                MarksObtained = dto.MarksObtained,
                Grade = scheme?.Grade,
                GradePoint = scheme?.GradePoint,
                Remarks = dto.Remarks
            };

            await _resultRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(SemesterResultDto dto)
        {
            var entity = await _resultRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            var scheme = await _gradingSchemeService.GetGradeForPercentageAsync(dto.MarksObtained);

            entity.MarksObtained = dto.MarksObtained;
            entity.Grade = scheme?.Grade;
            entity.GradePoint = scheme?.GradePoint;
            entity.Remarks = dto.Remarks;
            await _resultRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _resultRepository.GetByIdAsync(id);
            if (entity != null) await _resultRepository.DeleteAsync(entity);
        }

        public async Task PublishAsync(Guid academicTermId)
        {
            var results = await _resultRepository.FindAsync(r => r.AcademicTermId == academicTermId);
            foreach (var result in results)
            {
                result.IsPublished = true;
                result.PublishedDate = DateTime.UtcNow;
                await _resultRepository.UpdateAsync(result);
            }
        }

        public async Task<TranscriptDto> GetTranscriptAsync(Guid studentId)
        {
            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student == null) return new TranscriptDto();

            var enrollments = await _enrollmentRepository.GetAllAsync(
                e => e.Program,
                e => e.CourseEnrollments);
            var enrollment = enrollments
                .Where(e => e.StudentId == studentId && e.Status == Domain.Enums.EnrollmentStatus.Active)
                .OrderByDescending(e => e.EnrollmentDate)
                .FirstOrDefault();

            var results = await _resultRepository.FindAsync(
                r => r.StudentId == studentId,
                r => r.Course,
                r => r.AcademicTerm);

            var published = results.Where(r => r.IsPublished).ToList();

            decimal totalCredits = 0;
            decimal totalGradePoints = 0;

            var items = published
                .OrderBy(r => r.AcademicTerm?.TermNumber)
                .Select(r =>
                {
                    var creditHours = r.Course?.CreditHours ?? 0;
                    var gradePoint = r.GradePoint ?? 0;
                    totalCredits += creditHours;
                    totalGradePoints += creditHours * gradePoint;
                    return new TranscriptItemDto
                    {
                        CourseId = r.CourseId,
                        CourseCode = r.Course?.Code ?? "",
                        CourseName = r.Course?.Name ?? "",
                        CreditHours = creditHours,
                        MarksObtained = r.MarksObtained,
                        Grade = r.Grade,
                        GradePoint = r.GradePoint,
                        AcademicTermId = r.AcademicTermId,
                        TermName = r.AcademicTerm?.Name
                    };
                })
                .ToList();

            var cgpa = totalCredits > 0 ? totalGradePoints / totalCredits : 0;

            return new TranscriptDto
            {
                StudentId = student.Id,
                StudentName = student.User?.FullName ?? "",
                StudentIdNumber = student.StudentIdNumber,
                ProgramId = enrollment?.ProgramId ?? Guid.Empty,
                ProgramName = enrollment?.Program?.Name,
                TotalCredits = totalCredits,
                TotalGradePoints = totalGradePoints,
                CGPA = cgpa,
                Items = items
            };
        }

        private static SemesterResultDto ToDto(SemesterResult r)
        {
            return new SemesterResultDto
            {
                Id = r.Id,
                StudentId = r.StudentId,
                StudentName = r.Student?.User?.FullName,
                CourseId = r.CourseId,
                CourseName = r.Course?.Name,
                CourseCode = r.Course?.Code,
                CreditHours = r.Course?.CreditHours ?? 0,
                AcademicTermId = r.AcademicTermId,
                TermName = r.AcademicTerm?.Name,
                MarksObtained = r.MarksObtained,
                Grade = r.Grade,
                GradePoint = r.GradePoint,
                Remarks = r.Remarks,
                IsPublished = r.IsPublished
            };
        }
    }
}
