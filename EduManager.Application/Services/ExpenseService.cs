using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IGenericRepository<Expense> _expenseRepository;
        private readonly ILogger<ExpenseService> _logger;

        public ExpenseService(IGenericRepository<Expense> expenseRepository, ILogger<ExpenseService> logger)
        {
            _expenseRepository = expenseRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
        {
            var expenses = await _expenseRepository.GetAllAsync(e => e.RecordedBy);
            return expenses.OrderByDescending(e => e.Date).Select(ToDto);
        }

        public async Task<ExpenseDto?> GetByIdAsync(Guid id)
        {
            var expense = await _expenseRepository.GetByIdAsync(id, e => e.RecordedBy);
            return expense == null ? null : ToDto(expense);
        }

        public async Task AddAsync(CreateExpenseDto dto, Guid recordedById)
        {
            var entity = new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                Category = dto.Category,
                Description = dto.Description,
                Date = dto.Date,
                RecordedById = recordedById,
                IsApproved = dto.IsApproved
            };
            await _expenseRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(ExpenseDto dto)
        {
            var entity = await _expenseRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.Title = dto.Title;
            entity.Amount = dto.Amount;
            entity.Category = dto.Category;
            entity.Description = dto.Description;
            entity.Date = dto.Date;
            entity.IsApproved = dto.IsApproved;
            await _expenseRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _expenseRepository.GetByIdAsync(id);
            if (entity != null) await _expenseRepository.DeleteAsync(entity);
        }

        public async Task ApproveAsync(Guid id)
        {
            var entity = await _expenseRepository.GetByIdAsync(id);
            if (entity == null) return;
            entity.IsApproved = true;
            await _expenseRepository.UpdateAsync(entity);
        }

        public async Task<decimal> GetTotalAsync()
        {
            var expenses = await _expenseRepository.GetAllAsync();
            return expenses.Where(e => e.IsApproved).Sum(e => e.Amount);
        }

        private static ExpenseDto ToDto(Expense e)
        {
            return new ExpenseDto
            {
                Id = e.Id,
                Title = e.Title,
                Amount = e.Amount,
                Category = e.Category,
                Description = e.Description,
                Date = e.Date,
                RecordedById = e.RecordedById,
                RecordedByName = e.RecordedBy?.FullName,
                IsApproved = e.IsApproved
            };
        }
    }
}
