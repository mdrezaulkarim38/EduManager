using System.Text;
using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Services;
using EduManager.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EduManager.Web.Controllers
{
    [EduAuthorize("Admin", "Teacher", "Accountant", "OfficeAssistant")]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Attendance(DateTime? from, DateTime? to)
        {
            var report = await _reportService.GetAttendanceReportAsync(from, to);
            ViewBag.From = from;
            ViewBag.To = to;
            return View(report);
        }

        public async Task<IActionResult> FeeCollection(DateTime? from, DateTime? to)
        {
            var report = await _reportService.GetFeeCollectionReportAsync(from, to);
            ViewBag.From = from;
            ViewBag.To = to;
            ViewBag.Total = await _reportService.GetTotalCollectedAsync(from, to);
            return View(report);
        }

        public async Task<IActionResult> ExamPerformance()
        {
            var report = await _reportService.GetExamPerformanceReportAsync();
            return View(report);
        }

        public async Task<IActionResult> Expenses(DateTime? from, DateTime? to)
        {
            var report = await _reportService.GetExpenseReportAsync(from, to);
            ViewBag.From = from;
            ViewBag.To = to;
            ViewBag.Total = await _reportService.GetTotalExpensesAsync(from, to);
            return View(report);
        }

        public async Task<IActionResult> ExportAttendanceCsv(DateTime? from, DateTime? to)
        {
            var report = await _reportService.GetAttendanceReportAsync(from, to);
            var csv = BuildCsv(new[] { "Student", "Class", "Date", "Status", "Remarks" },
                report.Select(r => new[] { r.StudentName ?? "", r.ClassName ?? "", r.Date.ToString("yyyy-MM-dd"), r.Status, r.Remarks ?? "" }));
            return File(csv, "text/csv", $"attendance-{DateTime.Now:yyyyMMdd}.csv");
        }

        public async Task<IActionResult> ExportFeeCollectionCsv(DateTime? from, DateTime? to)
        {
            var report = await _reportService.GetFeeCollectionReportAsync(from, to);
            var csv = BuildCsv(new[] { "Receipt", "Student", "Amount", "Date", "Method", "Collected By" },
                report.Select(r => new[] { r.ReceiptNumber ?? "", r.StudentName ?? "", r.Amount.ToString("F2"), r.PaymentDate.ToString("yyyy-MM-dd"), r.PaymentMethod ?? "", r.CollectedByName ?? "" }));
            return File(csv, "text/csv", $"fee-collection-{DateTime.Now:yyyyMMdd}.csv");
        }

        public async Task<IActionResult> ExportExamPerformanceCsv()
        {
            var report = await _reportService.GetExamPerformanceReportAsync();
            var csv = BuildCsv(new[] { "Student", "Exam", "Class", "Subject", "Obtained", "Total", "Percentage", "Grade" },
                report.Select(r => new[] { r.StudentName ?? "", r.ExamTitle ?? "", r.ClassName ?? "", r.SubjectName ?? "", r.MarksObtained.ToString("F2"), r.TotalMarks.ToString("F2"), r.Percentage.ToString("F2"), r.Grade ?? "" }));
            return File(csv, "text/csv", $"exam-performance-{DateTime.Now:yyyyMMdd}.csv");
        }

        public async Task<IActionResult> ExportExpensesCsv(DateTime? from, DateTime? to)
        {
            var report = await _reportService.GetExpenseReportAsync(from, to);
            var csv = BuildCsv(new[] { "Title", "Category", "Amount", "Date", "Recorded By", "Status" },
                report.Select(r => new[] { r.Title, r.Category ?? "", r.Amount.ToString("F2"), r.Date.ToString("yyyy-MM-dd"), r.RecordedByName ?? "", r.IsApproved ? "Approved" : "Pending" }));
            return File(csv, "text/csv", $"expenses-{DateTime.Now:yyyyMMdd}.csv");
        }

        private static byte[] BuildCsv(string[] headers, IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(CsvEscape)));
            foreach (var row in rows)
            {
                sb.AppendLine(string.Join(",", row.Select(CsvEscape)));
            }
            return new UTF8Encoding(true).GetBytes(sb.ToString());
        }

        private static string CsvEscape(string value)
        {
            value = value.Replace("\"", "\"\"");
            return $"\"{value}\"";
        }
    }
}
