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
                    Email ="Admin@Gym.com",
                    PhoneNumber="01018224388"

                };
                var Result =await userManager.CreateAsync(SuperAdmin, "P@ssw0rd123");
                if (Result.Succeeded)
                    await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");

////////------------------------------------------------------------------------------------

                var Admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "FrontDesk@Gym.com",
                    PhoneNumber = "01556898857"
                };
                 Result = await userManager.CreateAsync(Admin, "P@ssw0rd456");
                if (Result.Succeeded)
                    await userManager.AddToRoleAsync(Admin, "Admin");

                var user = new ApplicationUser()
                {
                    FirstName = "Yousef",
                    LastName = "Elsrogy",
                    UserName = "YousefElsrogy",
                    Email = "yosefelsrogy3@gmail.com",
                    PhoneNumber = "01010151213"
                };
                Result = await userManager.CreateAsync(user, "P@ssw0rd000");
                if (Result.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");

            }
        }
    }
}
