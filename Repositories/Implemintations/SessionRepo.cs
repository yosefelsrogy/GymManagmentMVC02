using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class SessionRepo : GenericRepo<Session>, ISessionRepo
    {
        public SessionRepo(GymDbContext dbcontext) : base(dbcontext)
        {
        }
    }
}
