using GymManagement.ViewModels.AccountViewModels;
using GymManagmentMVC02.MailHelpers;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.Users;
using GymManagmentMVC02.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace GymManagmentMVC02.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IMailService mailservice;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IMailService mailservice)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mailservice = mailservice;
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

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet,AllowAnonymous]
        public IActionResult ForgetPassword()
        
        {
            return View();
        }
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                //1-Generatedtoken
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                //2-generate url
               var resetLink = Url.Action(
                                      action: "ResetPassword",
                                        controller: "Account",
                                        values: new { email = user.Email, token },
                                        protocol: Request.Scheme);
                //schema/Account/ResetPassword?Email=joo@gmail.com&token=2461
                //3-SendEmail
                await mailservice.SendEmailAsync(new MailHelpers.Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = MailTrmplet.ResetPassword(user.FirstName,resetLink)//html
                });

            }
            return RedirectToAction("CheckInbox");
        }
        [HttpGet, AllowAnonymous]
        public IActionResult CheckInbox()
        {
            return View();
        }
        [HttpGet, AllowAnonymous]
        public IActionResult ResetPassword(string email,string token)
        {
            if (email is null || token is null) return BadRequest();
            return View(new ResetPasswordViewModel() { Email = email, Token = token });

        }
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction("Login");
            var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed successfuly";
                return RedirectToAction("Login");
            }

            foreach(var err in result.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }

            return View(model);
        }
    }
}
