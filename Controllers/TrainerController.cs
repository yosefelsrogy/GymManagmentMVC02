using GymManagement.ViewModels.Trainer;
using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentMVC02.Controllers
{
    public class TrainerController : Controller
    {

        readonly ITrainerRepo _trainerRepo;
        readonly ITrainerService _trainerService;
        public TrainerController(ITrainerRepo trainerRepo, ITrainerService TrainerService)
        {
            _trainerRepo = trainerRepo;
            _trainerService = TrainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var Trainerss = await _trainerService.GetAlllAsync(ct);
            return View(Trainerss);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel newtrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newtrainer);

            var result = await _trainerService.AddAsync(newtrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists.");
                return View(newtrainer);
            }
            TempData["SuccessMessage"] = "Trainer created successfully.";

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainerUP = await _trainerService.GetTrainerForUpdateAsync(id, ct);
            if (trainerUP is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainerUP);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerUpdateViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedMember);
            }

            var result = await _trainerService.UpdateTrainerAsync(id, updatedMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exists.");
                return View(updatedMember);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Trainer not found or cannot be deleted.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully.";
            }
            return RedirectToAction("Index");


        }
    }
}