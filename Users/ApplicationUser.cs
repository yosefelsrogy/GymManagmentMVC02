using Microsoft.AspNetCore.Identity;

namespace GymManagmentMVC02.Users
{
    public class ApplicationUser:IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
