using GymManagmentMVC02.Models;
namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IplanRepo
    {
        public Task<List<Plans>> GetAllPlansAsync(CancellationToken ct=default);
        public Task<Plans?> GetPlanByIdAsync(int Id, CancellationToken ct=default);
        public Task<int> SaveChangeAsync(CancellationToken ct=default);
    }
}
