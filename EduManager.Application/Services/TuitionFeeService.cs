using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class TuitionFeeService : ITuitionFeeService
    {
        private readonly IGenericRepository<TuitionFee> _feeRepository;
        private readonly ILogger<TuitionFeeService> _logger;

        public TuitionFeeService(IGenericRepository<TuitionFee> feeRepository, ILogger<TuitionFeeService> logger)
        {
            _feeRepository = feeRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<TuitionFeeDto>> GetAllAsync()
        {
            var fees = await _feeRepository.GetAllAsync();
            return fees.Select(f => new TuitionFeeDto
            {
                Id = f.Id,
                StudentId = f.StudentId,
                StudentName = f.Student?.User?.FullName ?? "",
                TotalAmount = f.TotalAmount,
                PaidAmount = f.PaidAmount,
                RemainingAmount = f.RemainingAmount,
                DueDate = f.DueDate,
                FeeType = f.FeeType
            });
        }

        public async Task<IEnumerable<TuitionFeeDto>> GetByStudentIdAsync(Guid studentId)
        {
            var fees = await _feeRepository.FindAsync(f => f.StudentId == studentId);
            return fees.Select(f => new TuitionFeeDto
            {
                Id = f.Id,
                StudentId = f.StudentId,
                StudentName = f.Student?.User?.FullName ?? "",
                TotalAmount = f.TotalAmount,
                PaidAmount = f.PaidAmount,
                RemainingAmount = f.RemainingAmount,
                DueDate = f.DueDate,
                FeeType = f.FeeType
            });
        }

        public async Task CreateAsync(CreateTuitionFeeDto feeDto)
        {
            var fee = new TuitionFee
            {
                StudentId = feeDto.StudentId,
                TotalAmount = feeDto.TotalAmount,
                PaidAmount = 0,
                DueDate = feeDto.DueDate,
                FeeType = feeDto.FeeType,
                Description = feeDto.Description
            };

            await _feeRepository.AddAsync(fee);
        }
    }
}
