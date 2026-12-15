using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.AspNetCore.Mvc;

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
            var result = await sessionService.GetAllSessions(ct);
            return View(result);
        }
        //[HttpGet]
        //public async Task<IActionResult> Create(CancellationToken ct=default)
        //{
        //    var result = await sessionService.GetAllSessions(ct);
        //    return View(result);
        //}
    }
}
