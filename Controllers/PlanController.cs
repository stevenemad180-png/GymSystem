using gym.Models.config;
using gym.Models.Entities;
using gym.Repositories.Classes;
using gym.Repositories.Interfaces;
using gym.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planrepo;
        private readonly IMemberShipRepository membershiprepo;
        public PlanController(IPlanRepository planrepo, IMemberShipRepository membershiprepo)
        {
            this.planrepo = planrepo;
            this.membershiprepo = membershiprepo;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plan = await planrepo.GetAllPlansAsync();
            var planvm = plan.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                 
                IsActive = p.IsActive,
                Price = p.Price,
                Name = p.Name
            });

            return View(planvm);
        }
        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {
            var plan = await planrepo.GetPlanByIdAsync(id, ct);
            if (plan is null|| !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));

            }
            var hasMembership = await membershiprepo.AnyAsync(m=>m.PlanId==id&&m.EndDate>DateTime.Now, ct);
            if (hasMembership)
            {
                return RedirectToAction(nameof(Index));

            }

            EditPlanModel editPlan = new EditPlanModel()
            {
                Name = plan.Name,
                Description=plan.Description,
                Price=plan.Price,
                DurationDays=plan.DurationDays

                
            };

            return View(editPlan);


        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanModel plan, CancellationToken ct = default)
        {
            var plandb = await planrepo.GetPlanByIdAsync(Id);
            if (plandb is null || !plandb.IsActive)
            {
                return RedirectToAction(nameof(Index));

            }
            var hasMembership = await membershiprepo.AnyAsync(m => m.PlanId == Id && m.EndDate > DateTime.Now, ct);
            if (hasMembership)
            {
                return RedirectToAction(nameof(Index));

            }

            plandb.Price = plan.Price;
            plandb.Description = plan.Description;
            plandb.DurationDays = plan.DurationDays;
            plandb.UpdatedAt = DateOnly.MaxValue ;

            var result =
                 await planrepo.updateAsync(ct);
            if(result>0)
            {
                return RedirectToAction(nameof(Index));

            }
            ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            return View(plan);



        }
    }
}
