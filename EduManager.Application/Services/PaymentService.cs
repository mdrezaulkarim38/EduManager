using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IGenericRepository<Payment> _paymentRepository;
        private readonly IGenericRepository<TuitionFee> _feeRepository;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            IGenericRepository<Payment> paymentRepository,
            IGenericRepository<TuitionFee> feeRepository,
            ILogger<PaymentService> logger)
        {
            _paymentRepository = paymentRepository;
            _feeRepository = feeRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var payments = await _paymentRepository.GetAllAsync(
                p => p.Student,
                p => p.Student.User,
                p => p.CollectedBy,
                p => p.CollectedBy!.User);
            return payments.Select(ToDto);
        }

        public async Task<PaymentDto?> GetByIdAsync(Guid id)
        {
            var payment = await _paymentRepository.GetByIdAsync(id,
                p => p.Student,
                p => p.Student.User,
                p => p.CollectedBy,
                p => p.CollectedBy!.User);
            return payment == null ? null : ToDto(payment);
        }

        public async Task<IEnumerable<PaymentDto>> GetByStudentIdAsync(Guid studentId)
        {
            var payments = await _paymentRepository.FindAsync(
                p => p.StudentId == studentId,
                p => p.Student,
                p => p.Student.User,
                p => p.CollectedBy,
                p => p.CollectedBy!.User);
            return payments.Select(ToDto);
        }

        public async Task CreateAsync(CreatePaymentDto paymentDto, Guid collectedById)
        {
            var payment = new Payment
            {
                StudentId = paymentDto.StudentId,
                Amount = paymentDto.Amount,
                PaymentDate = DateTime.UtcNow,
                PaymentMethod = paymentDto.PaymentMethod,
                Remarks = paymentDto.Remarks,
                ReceiptNumber = $"RCP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8]}",
                CollectedById = collectedById
            };

            await _paymentRepository.AddAsync(payment);

            var fees = await _feeRepository.FindAsync(f =>
                f.StudentId == paymentDto.StudentId && f.IsActive);

            foreach (var fee in fees.Where(f => f.RemainingAmount > 0))
            {
                var toPay = Math.Min(paymentDto.Amount, fee.RemainingAmount);
                fee.PaidAmount += toPay;
                fee.UpdatedAt = DateTime.UtcNow;
                await _feeRepository.UpdateAsync(fee);
                break;
            }
        }

        private static PaymentDto ToDto(Payment p)
        {
            return new PaymentDto
            {
                Id = p.Id,
                StudentId = p.StudentId,
                StudentName = p.Student?.User?.FullName ?? "",
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                ReceiptNumber = p.ReceiptNumber,
                CollectedByName = p.CollectedBy?.User?.FullName
            };
        }
    }
}
