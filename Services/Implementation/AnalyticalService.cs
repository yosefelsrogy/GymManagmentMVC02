using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels.Analysis;

namespace GymManagmentMVC02.Services.Implementation
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepo memberRepo;
        public readonly ITrainerRepo TrainerRepo;
        private readonly IMemberShipRepo memberShipRepo;
        private readonly IplanRepo planRepo;
        private readonly ISessionRepo sessionRepo;

        public AnalyticalService(IMemberRepo memberRepo,
                                   ITrainerRepo trainerRepo,
                                    IMemberShipRepo memberShipRepo,
                                    IplanRepo planRepo,
                                    ISessionRepo sessionRepo    )
            {
            this.memberRepo = memberRepo;
            this.TrainerRepo = trainerRepo;
            this.memberShipRepo = memberShipRepo;
            this.planRepo = planRepo;
            this.sessionRepo = sessionRepo;
        }

     

        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var activePlans = await planRepo.GetAllPlansAsync(p=>p.IsActive,ct);
            return new AnalyticalViewModel()
            {
                TotalMembers = await memberRepo.CountAsync(null, ct),
                TotalTrainers = await TrainerRepo.CountAsync(null, ct),
                ActiveMembers = await memberRepo.CountAsync(m => m.Plans.Any(s => s.StartDate <= DateTime.Now && s.EndDate > DateTime.Now)),//ActivePlan
                UpComingSessions = await sessionRepo.CountAsync(s => s.StartDate > DateTime.Now),
                OnGoingSessions = await sessionRepo.CountAsync(s => s.StartDate <= DateTime.Now),
                CompletedSessions = await sessionRepo.CountAsync(s => s.EndDate <= DateTime.Now),
                ActivePlans = activePlans.Count()
            };
        }
    }
}
