using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class MemberShipRepo : IMemberShipRepo
    {
        private readonly GymDbContext DbContext;
        public MemberShipRepo(GymDbContext cont)
        {
            this.DbContext = cont;
        }


        public async Task<bool> AnyAsync(Expression<Func<PlanMember, bool>> Ex, CancellationToken ct = default)
        {
           return await DbContext.PlanMembers.AnyAsync(Ex, ct);
        }
    }
}
