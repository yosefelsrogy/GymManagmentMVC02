using AutoMapper;
using GymManagement.ViewModels.SessionViewModels;
using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;

namespace GymManagmentMVC02.Services.Implementation
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepo sessionRepo;
        private readonly IGenericRepo<Session> genericRepo;
        private readonly IMapper mapper;

        public SessionService(ISessionRepo sessionRepo,
                                             IGenericRepo<Session> genericRepo,
                                                IMapper mapper)
           {
            this.sessionRepo = sessionRepo;
            this.genericRepo = genericRepo;
            this.mapper = mapper;
        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default)
        {
            var session = await genericRepo.GetAllAsync(ct);

            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>( session);

            return sessionVM;

        }
    }
}
