using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<PaymentDto>> GetByStudentIdAsync(Guid studentId);
        Task CreateAsync(CreatePaymentDto paymentDto, Guid collectedById);
    }
}
