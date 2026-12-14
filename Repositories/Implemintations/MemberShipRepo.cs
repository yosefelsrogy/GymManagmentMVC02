using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class MemberShipRepo : GenericRepo<PlanMember>, IMemberShipRepo
    {
        private readonly GymDbContext DbContext;
        public MemberShipRepo(GymDbContext cont) : base(cont)
        {
            this.DbContext = cont;
        }

        public async Task<DateTime?> GetLatesEndDate(int memberId, DateTime d, CancellationToken ct = default)
        {
            return await DbContext.PlanMembers.Where(m => m.MemberId == memberId && m.EndDate > d).MaxAsync(m =>(DateTime?) m.EndDate, ct);
        }

        async Task<IEnumerable<PlanMember>> IMemberShipRepo.GetAllMembershipsAsync(Expression<Func<PlanMember, bool>>? filter, CancellationToken ct)
        {
            return filter is null ?
                   await DbContext.PlanMembers.Include(m => m.Member).Include(p => p.Plan).ToListAsync(ct)
                  : await DbContext.PlanMembers.Include(m => m.Member).Include(p => p.Plan).Where(filter).ToListAsync(ct);
        }
    }
}
