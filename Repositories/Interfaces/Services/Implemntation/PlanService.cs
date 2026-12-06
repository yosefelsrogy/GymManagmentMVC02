using GymManagmentMVC02.Repositories.Implemintations;
using GymManagmentMVC02.Repositories.Interfaces.Services.Interfaces;
using GymManagmentMVC02.ViewModels;

namespace GymManagmentMVC02.Repositories.Interfaces.Services.Implemntation
{
    public class PlanService : IplanService
    {
        public readonly IplanRepo _PlanRepo;
        public PlanService(IplanRepo PlanRepo)
        {
            _PlanRepo = PlanRepo;
        }
        public async Task<IEnumerable<GetEditPlanVm>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await _PlanRepo.GetAllPlansAsync();
            var Vm = plans.Select(p => new GetEditPlanVm
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return Vm;
        }
    }
}
