using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentMVC02.Controllers
{
    public class MemberController : Controller
    {
        readonly IMemberRepo _memberRepo;
        readonly IMemberService _memberService;
        public MemberController(IMemberRepo memberRepo, IMemberService memberService)
        {
            _memberRepo = memberRepo;
            _memberService = memberService;
        }
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllPlansAsync();
            return View(members);
        }
        public async Task<IActionResult> Details(int id)
        {
            var member = await _memberService.GetMemberDetailsAsync(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }
    }
}
