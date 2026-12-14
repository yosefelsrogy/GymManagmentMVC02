using GymManagmentMVC02.Models;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IMemberShipRepo: IGenericRepo<PlanMember>
    {
        Task<IEnumerable<PlanMember>> GetAllMembershipsAsync(Expression<Func<PlanMember, bool>>? filter = null, CancellationToken ct = default);
        Task<DateTime?> GetLatesEndDate(int memberId, DateTime d, CancellationToken ct = default);

    }
}
