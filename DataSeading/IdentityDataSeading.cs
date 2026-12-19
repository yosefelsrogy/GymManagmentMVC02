using GymManagmentMVC02.Users;
using Microsoft.AspNetCore.Identity;

namespace GymManagmentMVC02.DataSeading
{
    public static class IdentityDataSeading
    {
        public static async Task IdentitySeadAsync(UserManager<ApplicationUser>userManager,RoleManager<IdentityRole> roleManager)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }
            if (!userManager.Users.Any())
            {
                var SuperAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName ="Admin",
                    UserName ="GymAdmin",
                    Email ="admin@gym.com",
                    PhoneNumber="01018224388"

                };
                var Result =await userManager.CreateAsync(SuperAdmin,"password");
                if (Result.Succeeded)
                    await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");

////////------------------------------------------------------------------------------------

                var Admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "frontdesk@gym.com",
                    PhoneNumber = "01556898857"
                };
                 Result = await userManager.CreateAsync(Admin, "password2");
                if (Result.Succeeded)
                    await userManager.AddToRoleAsync(Admin, "Admin");

            }
        }
    }
}
