using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class MemberRepo : IMemberRepo
    {
        private readonly GymDbContext DbContext;
        public MemberRepo(GymDbContext dbcontext)
        {
            DbContext = dbcontext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await DbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await DbContext.Members.FindAsync(id, ct);
        }
    }
}
