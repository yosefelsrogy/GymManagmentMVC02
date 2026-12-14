using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class MemberRepo : GenericRepo<Member>, IMemberRepo
    {
        private GymDbContext dbcontext;

        public MemberRepo(GymDbContext dbcontext) : base(dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public Task<string?> GetPhotoAsync(int memberid, CancellationToken ct)
        {
            return dbcontext.Members.AsNoTracking().Where(m => m.Id == memberid)
                                                        .Select(p => p.Photo).FirstOrDefaultAsync(ct); 
        }
    }
}