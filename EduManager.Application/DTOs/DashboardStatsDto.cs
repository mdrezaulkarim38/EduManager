using EduManager.Domain.Enums;

namespace EduManager.Application.DTOs
{
    public class DashboardStatsDto
    {
        public InstitutionType InstitutionType { get; set; } = InstitutionType.School;
        public string? InstitutionName { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
        public int ClassCount { get; set; }
        public int BatchCount { get; set; }
        public int DepartmentCount { get; set; }
        public int ProgramCount { get; set; }
        public int CourseCount { get; set; }
        public int ExamCount { get; set; }
        public int MockTestCount { get; set; }
        public int PaymentCount { get; set; }
        public decimal TotalCollected { get; set; }
        public int ExpenseCount { get; set; }
        public decimal TotalExpenses { get; set; }
        public int TodayAttendance { get; set; }
        public int PresentToday { get; set; }
        public int PendingPayments { get; set; }
        public int ActiveEnrollments { get; set; }
    }
}
