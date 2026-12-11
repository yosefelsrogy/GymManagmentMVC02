using GymManagmentMVC02.ViewModels.Plan;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface IplanService
    {
       public Task<IEnumerable<GetEditPlanVm>> GetAllPlanAsync(CancellationToken ct);
        Task<GetEditPlanVm?> GetPlanByIdAsync(int Id, CancellationToken ct);
        Task<int> SaveChangeAsync(CancellationToken ct);
    }
}
