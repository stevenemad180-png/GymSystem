using gym.Models.Entities;

namespace gym.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct=default);
        Task<bool> updateAsync(CancellationToken ct = default);
    }
}
