using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IGenericRepository<Institution> _institutionRepository;
        private readonly IGenericRepository<Student> _studentRepository;
        private readonly IGenericRepository<Teacher> _teacherRepository;
        private readonly IGenericRepository<SchoolClass> _classRepository;
        private readonly IGenericRepository<Batch> _batchRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IGenericRepository<AcademicProgram> _programRepository;
        private readonly IGenericRepository<Course> _courseRepository;
        private readonly IGenericRepository<Exam> _examRepository;
        private readonly IGenericRepository<MockTest> _mockTestRepository;
        private readonly IGenericRepository<Payment> _paymentRepository;
        private readonly IGenericRepository<Expense> _expenseRepository;
        private readonly IGenericRepository<Attendance> _attendanceRepository;
        private readonly IGenericRepository<Enrollment> _enrollmentRepository;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            IGenericRepository<Institution> institutionRepository,
            IGenericRepository<Student> studentRepository,
            IGenericRepository<Teacher> teacherRepository,
            IGenericRepository<SchoolClass> classRepository,
            IGenericRepository<Batch> batchRepository,
            IGenericRepository<Department> departmentRepository,
            IGenericRepository<AcademicProgram> programRepository,
            IGenericRepository<Course> courseRepository,
            IGenericRepository<Exam> examRepository,
            IGenericRepository<MockTest> mockTestRepository,
            IGenericRepository<Payment> paymentRepository,
            IGenericRepository<Expense> expenseRepository,
            IGenericRepository<Attendance> attendanceRepository,
            IGenericRepository<Enrollment> enrollmentRepository,
            ILogger<DashboardService> logger)
        {
            _institutionRepository = institutionRepository;
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository;
            _classRepository = classRepository;
            _batchRepository = batchRepository;
            _departmentRepository = departmentRepository;
            _programRepository = programRepository;
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _mockTestRepository = mockTestRepository;
            _paymentRepository = paymentRepository;
            _expenseRepository = expenseRepository;
            _attendanceRepository = attendanceRepository;
            _enrollmentRepository = enrollmentRepository;
            _logger = logger;
        }

        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            var institutions = await _institutionRepository.GetAllAsync();
            var institution = institutions.FirstOrDefault();

            var today = DateTime.UtcNow.Date;
            var payments = await _paymentRepository.GetAllAsync();
            var expenses = await _expenseRepository.GetAllAsync();
            var attendances = await _attendanceRepository.GetAllAsync();
            var enrollments = await _enrollmentRepository.GetAllAsync();

            return new DashboardStatsDto
            {
                InstitutionType = institution?.Type ?? Domain.Enums.InstitutionType.School,
                InstitutionName = institution?.Name,
                StudentCount = await _studentRepository.CountAsync(),
                TeacherCount = await _teacherRepository.CountAsync(),
                ClassCount = await _classRepository.CountAsync(),
                BatchCount = await _batchRepository.CountAsync(),
                DepartmentCount = await _departmentRepository.CountAsync(),
                ProgramCount = await _programRepository.CountAsync(),
                CourseCount = await _courseRepository.CountAsync(),
                ExamCount = await _examRepository.CountAsync(),
                MockTestCount = await _mockTestRepository.CountAsync(),
                PaymentCount = payments.Count(),
                TotalCollected = payments.Sum(p => p.Amount),
                ExpenseCount = expenses.Count(),
                TotalExpenses = expenses.Where(e => e.IsApproved).Sum(e => e.Amount),
                TodayAttendance = attendances.Count(a => a.Date.Date == today),
                PresentToday = attendances.Count(a => a.Date.Date == today && a.Status == "Present"),
                PendingPayments = payments.Count(p => p.Amount > 0),
                ActiveEnrollments = enrollments.Count(e => e.Status == Domain.Enums.EnrollmentStatus.Active)
            };
        }
    }
}
