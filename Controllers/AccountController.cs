using GymManagement.ViewModels.AccountViewModels;
using GymManagmentMVC02.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace GymManagmentMVC02.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }



        [HttpGet,AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost,AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);

        var userEmail = await userManager.FindByEmailAsync(login.Email);
                 if (userEmail is not null)
                        {
                           var pass = await signInManager.PasswordSignInAsync(userEmail, login.Password, login.RememberMe, true);
                                if (pass.Succeeded)
                                {
                                    return RedirectToAction("Index", "Home");
                                }
                                if (pass.IsLockedOut)
                                {
                                    ModelState.AddModelError(string.Empty, "account is locked try again Later");
                                    return View(login);
                                }
                         }
                 ModelState.AddModelError(string.Empty, "Invalid Email Or Password");
                      return View(login);
         }
    }
}
//var pass = await signInManager.PasswordSignInAsync(
//    userEmail.UserName ?? login.Email,
//    login.Password,
//    login.RememberMe,
//    true);