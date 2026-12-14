using GymManagmentMVC02.Models;
using System.Linq.Expressions;
namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IplanRepo : IGenericRepo<Plans>
    {
        public Task<List<Plans>> GetAllPlansAsync(Expression<Func<Plans, bool>>? predicate, CancellationToken ct=default);
        public Task<Plans?> GetPlanByIdAsync(int Id, CancellationToken ct=default);
        public Task<int> SaveChangeAsync(CancellationToken ct=default);
    }
}
