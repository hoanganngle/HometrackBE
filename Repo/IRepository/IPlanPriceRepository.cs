using BusinessObject.Models;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repo.IRepository
{
    public interface IPlanPriceRepository 
    {
        Task<PlanPrice?> GetActiveByIdWithPlanAsync(Guid planPriceId);
        Task<PlanPrice?> GetByIdAsync(Guid id);

        Task<PlanPrice?> GetLatestByPlanAsync(Guid planId);

        Task<IEnumerable<PlanPrice>> GetAllAsync();
        Task AddAsync(PlanPrice planPrice);
        Task UpdateAsync(PlanPrice planPrice);

        //Plan
        Task<List<Plan>> GetAllAsync(bool? isActive = null, CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(Guid planId, CancellationToken ct = default);
        Task<Plan?> GetByCodeAsync(string code, CancellationToken ct = default);

        Task AddAsync(Plan plan, CancellationToken ct = default);
        Task UpdateAsync(Plan plan, CancellationToken ct = default);
        Task DeleteAsync(Plan plan, CancellationToken ct = default);
    }
}
