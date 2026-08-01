namespace EduManager.Application.DTOs
{
    public class AttendanceReportDto
    {
        public string? StudentName { get; set; }
        public string? ClassName { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "Present";
        public string? Remarks { get; set; }
    }

    public class FeeCollectionReportDto
    {
        public string? ReceiptNumber { get; set; }
        public string? StudentName { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? CollectedByName { get; set; }
    }

    public class ExamPerformanceReportDto
    {
        public string? StudentName { get; set; }
        public string? ExamTitle { get; set; }
        public string? ClassName { get; set; }
        public string? SubjectName { get; set; }
        public decimal MarksObtained { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public string? Grade { get; set; }
    }

    public class ExpenseReportDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string? RecordedByName { get; set; }
        public bool IsApproved { get; set; }
    }
}
