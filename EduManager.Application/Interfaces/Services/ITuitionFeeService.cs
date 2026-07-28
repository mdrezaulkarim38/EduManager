using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface ITuitionFeeService
    {
        Task<IEnumerable<TuitionFeeDto>> GetAllAsync();
        Task<IEnumerable<TuitionFeeDto>> GetByStudentIdAsync(Guid studentId);
        Task CreateAsync(CreateTuitionFeeDto feeDto);
    }
}
