using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels.Plan;

namespace GymManagmentMVC02.Services.Implementation
{
    public class PlanService : IplanService
    {
        private readonly IplanRepo planRepo;
        public PlanService(IplanRepo planRepo)
        {
            this.planRepo = planRepo;
        }

        public async Task<IEnumerable<GetEditPlanVm>> GetAllPlanAsync(CancellationToken ct)
        {
            var plans = await planRepo.GetAllPlansAsync(null,ct);
            var planViewModels = plans.Select(p => new GetEditPlanVm
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description= p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return planViewModels;
        }

        public async Task<GetEditPlanVm?> GetPlanByIdAsync(int Id, CancellationToken ct)
        {
            var plan = await planRepo.GetPlanByIdAsync(Id, ct);
            var planViewModel = new GetEditPlanVm()
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive
            };
            return planViewModel;
        }

        public async Task<int> SaveChangeAsync(CancellationToken ct)
        {
           var result = await planRepo.SaveChangeAsync(ct);
            return result;
        }
    }
    
   }

