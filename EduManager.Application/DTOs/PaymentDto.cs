namespace EduManager.Application.DTOs
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? CollectedByName { get; set; }
    }

    public class CreatePaymentDto
    {
        public Guid StudentId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Remarks { get; set; }
    }
}
