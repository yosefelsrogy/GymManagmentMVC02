using GymManagement.ViewModels.SessionViewModels;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class SessionRepo : GenericRepo<Session>, ISessionRepo
    {
        private readonly GymDbContext dbcontext;
        public SessionRepo(GymDbContext dbcontext) : base(dbcontext)
        {
           this.dbcontext=dbcontext;
        }

        public async Task<Session?> GetSessionDetailsWhithTrainerName(int id, CancellationToken ct = default)
        {
            var Details = await dbcontext.Sessions.Include(t => t.Trainer)
                                                       .FirstOrDefaultAsync(s => s.Id == id);
            if(Details == null)return null;

          return Details;
        }
    }
}
