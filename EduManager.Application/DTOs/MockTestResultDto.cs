namespace EduManager.Application.DTOs
{
    public class MockTestResultDto
    {
        public Guid Id { get; set; }
        public Guid MockTestId { get; set; }
        public string? MockTestTitle { get; set; }
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Grade { get; set; }
        public string? Remarks { get; set; }
    }

    public class CreateMockTestResultDto
    {
        public Guid MockTestId { get; set; }
        public Guid StudentId { get; set; }
        public decimal MarksObtained { get; set; }
        public string? Remarks { get; set; }
    }

    public class BatchPerformanceDto
    {
        public Guid StudentId { get; set; }
        public string? StudentName { get; set; }
        public int TestsTaken { get; set; }
        public decimal TotalObtained { get; set; }
        public decimal TotalPossible { get; set; }
        public decimal AveragePercentage { get; set; }
        public string? AverageGrade { get; set; }
    }
}
