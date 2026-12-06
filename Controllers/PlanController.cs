using gym.Models.config;
using gym.Models.Entities;
using gym.Repositories.Classes;
using gym.Repositories.Interfaces;
using gym.Servies.interfaces;
using gym.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gym.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planrepo;
        private readonly IMemberShipRepository membershiprepo;
        private readonly IplanServies planservies;
        public PlanController(IPlanRepository planrepo, IMemberShipRepository membershiprepo, IplanServies planservies)
        {
            this.planrepo = planrepo;
            this.membershiprepo = membershiprepo;
            this.planservies = planservies;
        }
        
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planvm = await planservies.GetAllPlansAsync(ct);

            return View(planvm);
        }

        [HttpGet]

        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {
            var editPlan = await planservies.GetPlanByIdAsync(id, ct);
            if (editPlan is null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(editPlan);


        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanModel plan, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View(plan);
            var result = await planservies.UpdatePlanAsync(Id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
            }


            return View(plan);



        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int Id,CancellationToken ct = default)
        {
            var result = await planservies.TogglePlanStatusAsync(Id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update plan status. Please try again.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
