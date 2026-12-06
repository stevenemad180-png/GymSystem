using gym.Models.config;
using gym.Models.Entities;
using gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace gym.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymdbContext context1;
        public PlanRepository(GymdbContext context)
        {
            context1 = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await context1.plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await context1.plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<bool> updateAsync(CancellationToken ct = default)
        {
            try
            {
                return await context1.SaveChangesAsync(ct) > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        
    }
}
