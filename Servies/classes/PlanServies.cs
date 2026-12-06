using gym.Models.Entities;
using gym.Repositories.Interfaces;
using gym.Servies.interfaces;
using gym.ViewModels.Plan;

namespace gym.Servies.classes
{
    public class PlanServies : IplanServies
    {
        private readonly IPlanRepository planrepo;
        private readonly IMemberShipRepository membershiprepo;

        public PlanServies(IPlanRepository planrepo, IMemberShipRepository membershiprepo)
        {
            this.planrepo = planrepo;
            this.membershiprepo = membershiprepo;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plan = await planrepo.GetAllPlansAsync(ct);
            var planvm = plan.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,

                IsActive = p.IsActive,
                Price = p.Price,
                Name = p.Name
            });
            return planvm;
        }

        public async Task<EditPlanModel?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            var plan = await planrepo.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var hasMembership = await membershiprepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership) return null;


            EditPlanModel editPlan = new EditPlanModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays


            };
            return editPlan;

        }


        public async Task<bool> UpdatePlanAsync(int Id, EditPlanModel plan, CancellationToken ct = default)
        {

            var plandb = await planrepo.GetPlanByIdAsync(Id);
            if (plandb is null || !plandb.IsActive) return false;

            var hasMembership = await membershiprepo.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (hasMembership) return false;



            plandb.Price = plan.Price;
            plandb.Description = plan.Description;
            plandb.DurationDays = plan.DurationDays;
            plandb.UpdatedAt = DateOnly.FromDateTime(
                DateTime.UtcNow
            );
            var result =
                 await planrepo.updateAsync(ct);
            if (result  is true) return true;
            return false;
            

        }
        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await planrepo.GetPlanByIdAsync(id, ct);
            if (plan is null) return false;
            var hasMembership = await membershiprepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMembership) return false;
            plan.IsActive = !plan.IsActive; 
            plan.UpdatedAt = DateOnly.MaxValue;
           return await planrepo.updateAsync(ct);



        }
    }
}
