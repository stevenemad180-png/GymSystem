using gym.Servies.classes;
using gym.Servies.interfaces;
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
    }
}
