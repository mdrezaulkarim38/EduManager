using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class BatchFeePlanService : IBatchFeePlanService
    {
        private readonly IGenericRepository<BatchFeePlan> _feePlanRepository;
        private readonly ILogger<BatchFeePlanService> _logger;

        public BatchFeePlanService(IGenericRepository<BatchFeePlan> feePlanRepository, ILogger<BatchFeePlanService> logger)
        {
            _feePlanRepository = feePlanRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<BatchFeePlanDto>> GetAllAsync()
        {
            var plans = await _feePlanRepository.GetAllAsync(p => p.Batch);
            return plans.OrderBy(p => p.Batch?.Name).Select(ToDto);
        }

        public async Task<IEnumerable<BatchFeePlanDto>> GetByBatchAsync(Guid batchId)
        {
            var plans = await _feePlanRepository.FindAsync(p => p.BatchId == batchId, p => p.Batch);
            return plans.Select(ToDto);
        }

        public async Task AddAsync(CreateBatchFeePlanDto dto)
        {
            var entity = new BatchFeePlan
            {
                BatchId = dto.BatchId,
                Name = dto.Name,
                Amount = dto.Amount,
                ValidFrom = dto.ValidFrom,
                ValidTo = dto.ValidTo,
                Description = dto.Description
            };
            await _feePlanRepository.AddAsync(entity);
        }

        public async Task UpdateAsync(BatchFeePlanDto dto)
        {
            var entity = await _feePlanRepository.GetByIdAsync(dto.Id);
            if (entity == null) return;

            entity.BatchId = dto.BatchId;
            entity.Name = dto.Name;
            entity.Amount = dto.Amount;
            entity.ValidFrom = dto.ValidFrom;
            entity.ValidTo = dto.ValidTo;
            entity.Description = dto.Description;
            await _feePlanRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _feePlanRepository.GetByIdAsync(id);
            if (entity != null) await _feePlanRepository.DeleteAsync(entity);
        }

        private static BatchFeePlanDto ToDto(BatchFeePlan p)
        {
            return new BatchFeePlanDto
            {
                Id = p.Id,
                BatchId = p.BatchId,
                BatchName = p.Batch?.Name,
                Name = p.Name,
                Amount = p.Amount,
                ValidFrom = p.ValidFrom,
                ValidTo = p.ValidTo,
                Description = p.Description
            };
        }
    }
}
