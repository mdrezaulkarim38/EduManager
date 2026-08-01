using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IExpenseService
    {
        Task<IEnumerable<ExpenseDto>> GetAllAsync();
        Task<ExpenseDto?> GetByIdAsync(Guid id);
        Task AddAsync(CreateExpenseDto dto, Guid recordedById);
        Task UpdateAsync(ExpenseDto dto);
        Task DeleteAsync(Guid id);
        Task ApproveAsync(Guid id);
        Task<decimal> GetTotalAsync();
    }
}
