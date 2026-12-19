using GymManagement.ViewModels.SessionViewModels;
using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentMVC02.Controllers
{
    public class SessionController:Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
                {
                     this.sessionService = sessionService;
                 }


        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
           var result= await sessionService.GetAllSessions(ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainersAsync(ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel vm, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await sessionService.CreateAsync(vm, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Cannot create this session");
            }

            await LoadTrainersAsync(ct);  
            return View(vm);
        }

        public async Task LoadTrainersAsync(CancellationToken ct, int? selectedTrainerId = null)
        {
            var trainers = await sessionService.GetTrainerSelectAsync(ct); 
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
        }

        public async Task<IActionResult> Details(int id,CancellationToken ct = default) 
        {
            var result = await sessionService.GetDetailsAsync(id, ct);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var result = await sessionService.GetSessionEditAsync(id, ct);
            if (result is null) return NotFound();

            await LoadTrainersAsync(ct,result.TrainerId);
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateSessionViewModel vm, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var updated = await sessionService.CheckUpdateAcync(vm, ct);
                if (updated)
                {
                    TempData["SuccessMessage"] = "Session updated successfully.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Cannot update this session.");
            }

            await LoadTrainersAsync(ct,vm.TrainerId);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>DeleteConfirmed(int id,CancellationToken ct=default) 
        {
            var deleted = await sessionService.DeleteSessionAcync(id, ct);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "Cannot delete this session.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var result = await sessionService.GetDetailsAsync(id, ct);
            if(result is  null) return NotFound();
            return View(result);
        }
    }
}
