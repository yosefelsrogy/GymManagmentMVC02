using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentMVC02.Controllers
{
    public class MembershipController: Controller
    {
        private readonly IMemberShipService memberShipService;

        public MembershipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await memberShipService.GetAllMembershipsAsync();
            return View(model);
        }

        [HttpGet]
        public  async Task<IActionResult> Create(CancellationToken ct)
        {
            var members = ViewBag.Members as SelectList;
            var plans = ViewBag.Plans as SelectList;
            var hasMembers = members?.Any() ?? false;
            var hasPlans = plans?.Any() ?? false;
            ViewBag.Members = new SelectList(await memberShipService.GetMemberForDropDown(ct), "MemberId", "MemberName");
            ViewBag.Plans = new SelectList(await memberShipService.GetPlanForDropDown(ct), "PlanId", "PlanName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel CreatVm,CancellationToken ct=default)
        {
            if (ModelState.IsValid)
            {
                var result = await memberShipService.CreateMembershipAsync(CreatVm, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "MemberShip Created Successfully";
                        return RedirectToAction("index");
                }
                ModelState.AddModelError(string.Empty, "Cannot create this MemberShip");
            }
            return View(CreatVm);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct = default)
        {
            var result = await memberShipService.CanceleMemberShipAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Canceled Successufuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Canceled this MemberShip";

            }
            return RedirectToAction("index");
        }
    }
}
