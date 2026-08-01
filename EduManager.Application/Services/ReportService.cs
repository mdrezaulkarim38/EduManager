using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IGenericRepository<Attendance> _attendanceRepository;
        private readonly IGenericRepository<Payment> _paymentRepository;
        private readonly IGenericRepository<Result> _resultRepository;
        private readonly IGenericRepository<Expense> _expenseRepository;
        private readonly ILogger<ReportService> _logger;

        public ReportService(
            IGenericRepository<Attendance> attendanceRepository,
            IGenericRepository<Payment> paymentRepository,
            IGenericRepository<Result> resultRepository,
            IGenericRepository<Expense> expenseRepository,
            ILogger<ReportService> logger)
        {
            _attendanceRepository = attendanceRepository;
            _paymentRepository = paymentRepository;
            _resultRepository = resultRepository;
            _expenseRepository = expenseRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(DateTime? from, DateTime? to)
        {
            var records = await _attendanceRepository.GetAllAsync(
                a => a.Student,
                a => a.Student.User,
                a => a.Student.SchoolClass);

            IEnumerable<Attendance> query = records;
            if (from.HasValue) query = query.Where(a => a.Date >= from.Value.Date);
            if (to.HasValue) query = query.Where(a => a.Date <= to.Value.Date.AddDays(1));

            return query
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Student?.User?.FullName)
                .Select(a => new AttendanceReportDto
                {
                    StudentName = a.Student?.User?.FullName,
                    ClassName = a.Student?.SchoolClass?.Name,
                    Date = a.Date,
                    Status = a.Status,
                    Remarks = a.Remarks
                });
        }

        public async Task<IEnumerable<FeeCollectionReportDto>> GetFeeCollectionReportAsync(DateTime? from, DateTime? to)
        {
            var payments = await _paymentRepository.GetAllAsync(
                p => p.Student,
                p => p.Student.User,
                p => p.CollectedBy,
                p => p.CollectedBy!.User);

            IEnumerable<Payment> query = payments;
            if (from.HasValue) query = query.Where(p => p.PaymentDate >= from.Value.Date);
            if (to.HasValue) query = query.Where(p => p.PaymentDate <= to.Value.Date.AddDays(1));

            return query
                .OrderByDescending(p => p.PaymentDate)
                .Select(p => new FeeCollectionReportDto
                {
                    ReceiptNumber = p.ReceiptNumber,
                    StudentName = p.Student?.User?.FullName,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    CollectedByName = p.CollectedBy?.User?.FullName
                });
        }

        public async Task<IEnumerable<ExamPerformanceReportDto>> GetExamPerformanceReportAsync()
        {
            var results = await _resultRepository.GetAllAsync(
                r => r.Student,
                r => r.Student.User,
                r => r.Exam,
                r => r.Exam.Class,
                r => r.Exam.Subject);

            return results
                .OrderBy(r => r.Exam?.Title)
                .ThenBy(r => r.Student?.User?.FullName)
                .Select(r =>
                {
                    var total = r.Exam?.TotalMarks ?? 0;
                    var percentage = total > 0 ? (r.MarksObtained / total) * 100 : 0;
                    return new ExamPerformanceReportDto
                    {
                        StudentName = r.Student?.User?.FullName,
                        ExamTitle = r.Exam?.Title,
                        ClassName = r.Exam?.Class?.Name,
                        SubjectName = r.Exam?.Subject?.Name,
                        MarksObtained = r.MarksObtained,
                        TotalMarks = total,
                        Percentage = Math.Round(percentage, 2),
                        Grade = r.Grade
                    };
                });
        }

        public async Task<IEnumerable<ExpenseReportDto>> GetExpenseReportAsync(DateTime? from, DateTime? to)
        {
            var expenses = await _expenseRepository.GetAllAsync(
                e => e.RecordedBy);

            IEnumerable<Expense> query = expenses;
            if (from.HasValue) query = query.Where(e => e.Date >= from.Value.Date);
            if (to.HasValue) query = query.Where(e => e.Date <= to.Value.Date.AddDays(1));

            return query
                .OrderByDescending(e => e.Date)
                .Select(e => new ExpenseReportDto
                {
                    Title = e.Title,
                    Category = e.Category,
                    Amount = e.Amount,
                    Date = e.Date,
                    RecordedByName = e.RecordedBy?.FullName,
                    IsApproved = e.IsApproved
                });
        }

        public async Task<decimal> GetTotalCollectedAsync(DateTime? from, DateTime? to)
        {
            var report = await GetFeeCollectionReportAsync(from, to);
            return report.Sum(r => r.Amount);
        }

        public async Task<decimal> GetTotalExpensesAsync(DateTime? from, DateTime? to)
        {
            var report = await GetExpenseReportAsync(from, to);
            return report.Where(r => r.IsApproved).Sum(r => r.Amount);
        }
    }
}
