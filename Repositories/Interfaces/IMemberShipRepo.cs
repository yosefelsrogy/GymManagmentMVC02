using GymManagmentMVC02.Models;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IMemberShipRepo
    {
        public Task<bool> AnyAsync(Expression<Func<PlanMember,bool>> Ex, CancellationToken ct = default);
     
    }
}
