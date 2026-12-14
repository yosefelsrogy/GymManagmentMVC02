using GymManagmentMVC02.Models;
using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManagmentMVC02.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticalService analyticalService;

        public HomeController(IAnalyticalService analyticalService)
                {
            this.analyticalService = analyticalService;
        }
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var result = await analyticalService.GetAnalyticalDataAsync(ct);
            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
