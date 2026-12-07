using gym.Models.config;
using gym.Servies.classes;
using gym.Servies.interfaces;
using gym.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace gym.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServiecs memberServices;

        public MemberController(IMemberServiecs memberServices)
        {
            this.memberServices = memberServices;
        }

        public async Task<IActionResult> Index()
        {
            var members = await memberServices.GetAllMembersAsync();
            return View(members);
        }

        public async Task<IActionResult> Details(int id)
        {
            var member = await memberServices.GetMemberByIdAsync(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return NotFound();
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }
            var result = await memberServices.AddMemberAsync(member);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to create member.";
                return View(member);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct=default!)
        {
            var member = await memberServices.GetMemberToUpdateAsync(id, ct);
            if(member==null)
            {
                TempData["ErrorMessage"] = "Failed to update member.";
                return View(member);
            }
            return View(member);


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    int id,
    MemberToUpdateViewModel upmember,
    CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(upmember);

            var result = await memberServices.UpdateMemberAsync(id, upmember, ct);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to update member.");
                return View(upmember);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";

            return RedirectToAction(nameof(Index));
        
    }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await memberServices.GetMemberByIdAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberServices.DeleteMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete member.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
