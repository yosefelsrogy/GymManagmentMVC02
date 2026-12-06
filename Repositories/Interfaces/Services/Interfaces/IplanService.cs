using GymManagmentMVC02.ViewModels;

namespace GymManagmentMVC02.Repositories.Interfaces.Services.Interfaces
{
    public interface IplanService
    {
        public Task<IEnumerable<GetEditPlanVm>> GetAllPlanAsync(CancellationToken ct = default);
        public Task<IEnumerable<EditPlanViewModel>> GetPlanFromReboAsync(int id,CancellationToken ct = default);
        public Task<bool> UpdatePlanAsync(int id,EditPlanViewModel ed,CancellationToken ct = default);
    }
}
