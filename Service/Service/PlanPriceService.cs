using BusinessObject.DTO.Plan;
using BusinessObject.Models;
using Repo.IRepository;
using Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Service
{
    public class PlanPriceService : IPlanPriceService
    {
        private readonly IPlanPriceRepository _repo;

        public PlanPriceService(IPlanPriceRepository repository)
        {
            _repo = repository;
        }

        public async Task<IEnumerable<PlanPriceDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            // Nếu không có dữ liệu → trả mảng rỗng []
            if (data == null || !data.Any())
                return new List<PlanPriceDto>();

            return data.Select(p => new PlanPriceDto
            {
                PlanPriceId = p.PlanPriceId,
                PlanId = p.PlanId,
                PlanName = p.Plan?.Name,
                Period = p.Period.ToString(),
                DurationInDays = p.DurationInDays,
                AmountVnd = p.AmountVnd,
                IsActive = p.IsActive,
                CreateAt = p.CreateAt,
                UpdateAt = p.UpdateAt
            });
        }

        public async Task<PlanPriceDto?> GetByIdAsync(Guid id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null)
                throw new Exception($"PlanPrice with ID {id} not found.");

            return new PlanPriceDto
            {
                PlanPriceId = p.PlanPriceId,
                PlanId = p.PlanId,
                PlanName = p.Plan?.Name,
                Period = p.Period.ToString(),
                DurationInDays = p.DurationInDays,
                AmountVnd = p.AmountVnd,
                IsActive = p.IsActive,
                CreateAt = p.CreateAt,
                UpdateAt = p.UpdateAt
            };
        }

        public async Task<PlanPriceDto> CreateAsync(PlanPriceCreateUpdateDto dto)
        {
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var vietnamNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);


            var entity = new PlanPrice
            {
                //PlanPriceId = Guid.NewGuid(),
                PlanId = dto.PlanId,
                Period = dto.Period,
                DurationInDays = dto.DurationInDays,
                AmountVnd = dto.AmountVnd,
                IsActive = dto.IsActive,
                CreateAt = vietnamNow
            };

            await _repo.AddAsync(entity);

            return new PlanPriceDto
            {
                //PlanPriceId = entity.PlanPriceId,
                PlanId = entity.PlanId,
                Period = entity.Period.ToString(),
                DurationInDays = entity.DurationInDays,
                AmountVnd = entity.AmountVnd,
                IsActive = entity.IsActive,
                CreateAt = entity.CreateAt
            };
        }

        public async Task<PlanPriceDto?> UpdateAsync(Guid id, PlanPriceCreateUpdateDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) 
                throw new Exception($"PlanPrice with ID {id} not found.");

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var vietnamNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);


            existing.PlanId = dto.PlanId;
            existing.Period = dto.Period;
            existing.DurationInDays = dto.DurationInDays;
            existing.AmountVnd = dto.AmountVnd;
            existing.IsActive = dto.IsActive;
            existing.UpdateAt = vietnamNow;

            await _repo.UpdateAsync(existing);

            return new PlanPriceDto
            {
                //PlanPriceId = existing.PlanPriceId,
                PlanId = existing.PlanId,
                PlanName = existing.Plan?.Name,
                Period = existing.Period.ToString(),
                DurationInDays = existing.DurationInDays,
                AmountVnd = existing.AmountVnd,
                IsActive = existing.IsActive,
                UpdateAt = existing.UpdateAt
            };
        }


        public async Task<List<PlanResponse>> GetAllAsync(bool? isActive, CancellationToken ct = default)
        {
            var items = await _repo.GetAllAsync(isActive, ct);
            return items.Select(Map).ToList();
        }

        public async Task<PlanResponse?> GetByIdAsync(Guid planId, CancellationToken ct = default)
        {
            var plan = await _repo.GetByIdAsync(planId, ct);
            return plan is null ? null : Map(plan);
        }

        public async Task<PlanResponse> CreateAsync(CreatePlanRequest request, CancellationToken ct = default)
        {
            // check unique Code (nếu bạn có unique index thì check này giúp trả lỗi đẹp hơn)
            var existing = await _repo.GetByCodeAsync(request.Code, ct);
            if (existing is not null)
                throw new InvalidOperationException($"Code '{request.Code}' đã tồn tại.");

            var plan = new Plan
            {
                Code = request.Code.Trim(),
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                IsActive = request.IsActive
            };

            await _repo.AddAsync(plan, ct);
            return Map(plan);
        }

        public async Task<PlanResponse> UpdateAsync(Guid planId, UpdatePlanRequest request, CancellationToken ct = default)
        {
            var plan = await _repo.GetByIdAsync(planId, ct)
                       ?? throw new KeyNotFoundException("Plan không tồn tại.");

            // Nếu đổi Code, check trùng
            if (!string.Equals(plan.Code, request.Code, StringComparison.OrdinalIgnoreCase))
            {
                var existed = await _repo.GetByCodeAsync(request.Code, ct);
                if (existed is not null && existed.PlanId != planId)
                    throw new InvalidOperationException($"Code '{request.Code}' đã tồn tại.");
            }

            plan.Code = request.Code.Trim();
            plan.Name = request.Name.Trim();
            plan.Description = request.Description?.Trim();
            plan.IsActive = request.IsActive;

            await _repo.UpdateAsync(plan, ct);
            return Map(plan);
        }

        public async Task<bool> DeleteAsync(Guid planId, CancellationToken ct = default)
        {
            var plan = await _repo.GetByIdAsync(planId, ct);
            if (plan is null) return false;

            await _repo.DeleteAsync(plan, ct);
            return true;
        }

        private static PlanResponse Map(Plan x) => new()
        {
            PlanId = x.PlanId,
            Code = x.Code,
            Name = x.Name,
            Description = x.Description,
            IsActive = x.IsActive
        };


    }
}
