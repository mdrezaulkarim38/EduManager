using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IReportService
    {
        Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(DateTime? from, DateTime? to);
        Task<IEnumerable<FeeCollectionReportDto>> GetFeeCollectionReportAsync(DateTime? from, DateTime? to);
        Task<IEnumerable<ExamPerformanceReportDto>> GetExamPerformanceReportAsync();
        Task<IEnumerable<ExpenseReportDto>> GetExpenseReportAsync(DateTime? from, DateTime? to);
        Task<decimal> GetTotalCollectedAsync(DateTime? from, DateTime? to);
        Task<decimal> GetTotalExpensesAsync(DateTime? from, DateTime? to);
    }
}
