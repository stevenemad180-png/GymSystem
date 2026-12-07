using gym.ViewModels.Plan;

namespace gym.Servies.interfaces
{
    public interface IplanServies
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanModel?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, EditPlanModel model, CancellationToken ct = default);
        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);



    }
}
