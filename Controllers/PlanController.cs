using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Implemintations;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Repositories.Interfaces.Services.Interfaces;
using GymManagmentMVC02.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymManagmentMVC02.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext;
        private readonly IMemberShipRepo memberShipRepo;
        private readonly IplanRepo PlanRepo;
        private bool hasMemberShips;

        public readonly IplanService Ps;

        public PlanController(IplanService Ps)
        {
            this.Ps = Ps;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var psVm = await Ps.GetAllPlanAsync(ct);

            return View(psVm) ; 
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int Id, CancellationToken ct)
        {
            var Plan = await PlanRepo.GetPlanByIdAsync(Id, ct);
            if (Plan is null)
            {
                //Error Massage
                return RedirectToAction("Index");
            }
            var hasMemberShips = await memberShipRepo.AnyAsync(x => x.PlanId == Id && x.EndDate > DateTime.Now, ct);
            if (hasMemberShips)
            {
                //Error Massage
                return RedirectToAction("Index");
            }
            Plan.IsActive = !Plan.IsActive;
            await dbContext.SaveChangesAsync(ct);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int Id,CancellationToken ct)
        {
            var Plan = await PlanRepo.GetPlanByIdAsync(Id, ct);
            if(Plan is null)
            {
                //Error Massage 
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction("Index");
            }
            var hasMemberShips = await memberShipRepo.AnyAsync(x => x.PlanId == Id && x.EndDate > DateTime.Now, ct);
            if(hasMemberShips)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                //Error Massage
                return RedirectToAction("Index");
            }

            EditPlanViewModel PlanVM = new EditPlanViewModel
            {
              
                Name = Plan.Name,
                Description = Plan.Description,
                Price = Plan.Price,
                DurationDays = Plan.DurationDays,

            };
            return View(PlanVM);
             
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel PlanVM, CancellationToken ct)
        {


            var PlanDb = await PlanRepo.GetPlanByIdAsync(id, ct);
            if (PlanDb is null|| !PlanDb.IsActive)
            {
                //Error Massage 
                TempData["ErrorMessage"] = "Plan Not Found";
                return RedirectToAction("Index");
            }
            var hasMemberShips = await memberShipRepo.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (hasMemberShips)
            {
                TempData["ErrorMessage"] = "Plan Not Found";
                //Error Massage
                return RedirectToAction("Index");
            }
            
            PlanDb.Price = PlanVM.Price;
            PlanDb.Description = PlanVM.Description;
            PlanDb.DurationDays = PlanVM.DurationDays;
            PlanDb.UpdatedAt = DateTime.Now;

            var result = await PlanRepo.SaveChangeAsync(ct);
            if(result > 0)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("Index");
          }
           

               ModelState.AddModelError("", "Failed to update the plan. Please try again.");
            return View(PlanVM);
            

        }

        

    }
}
