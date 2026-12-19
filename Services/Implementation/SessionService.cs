using AutoMapper;
using GymManagement.ViewModels.SessionViewModels;
using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Repositories.Implemintations;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Management.ResourceManager.Fluent.Core;

namespace GymManagmentMVC02.Services.Implementation
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepo sessionRepo;
        private readonly IGenericRepo<Session> genericRepo;
        private readonly ITrainerRepo trainerRepo;
        private readonly IMapper mapper;

        public SessionService(ISessionRepo sessionRepo,
                              IGenericRepo<Session> genericRepo,
                              ITrainerRepo trainerRepo,
                              IMapper mapper)
        {


            this.sessionRepo = sessionRepo;
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;

        }

        public async Task<bool> CheckUpdateAcync(UpdateSessionViewModel vm, CancellationToken ct = default)
        {
            var exisSession = await sessionRepo.GetByIdAsync(vm.Id, ct);
            if (exisSession is null) return false;

            // لا يمكن تعديل سيشن بدأت بالفعل
            if (exisSession.StartDate <= DateTime.Now) return false;

            // التحقق من وجود المدرب وصحة تواريخ البداية والنهاية
            if (!await trainerRepo.AnyAsync(t => t.Id == vm.TrainerId, ct)) return false;
            if (vm.EndDate <= vm.StartDate || vm.StartDate < DateTime.Now) return false;

            // التحقق من عدم وجود تداخل مع سيشنات أخرى لنفس المدرب (باستثناء السيشن الحالية)
            var overlap = await sessionRepo.AnyAsync(s =>
                s.Id != vm.Id &&
                s.TrainerId == vm.TrainerId &&
                vm.StartDate < s.EndDate.AddMinutes(59) &&
                vm.EndDate > s.StartDate, ct);

            if (overlap) return false;

            mapper.Map(vm, exisSession);
            return await sessionRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> CreateAsync(CreateSessionViewModel vm, CancellationToken ct = default)
        {
            if (!await trainerRepo.AnyAsync(t => t.Id == vm.TrainerId, ct)) return false;
            if (vm.EndDate <= vm.StartDate || vm.StartDate < DateTime.Now ) return false;


            var overlap = await sessionRepo.AnyAsync(s => s.TrainerId == vm.TrainerId
                                                       && vm.StartDate < s.EndDate.AddMinutes(59)
                                                       && vm.EndDate > s.StartDate, ct);
            if (overlap) return false;

            var session = mapper.Map<Session>(vm);
            return await sessionRepo.AddAsync(session, ct) > 0;
        }

        public async Task<bool> DeleteSessionAcync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null) return false;

            if (session.StartDate <= DateTime.Now) return false;

            return await sessionRepo.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default)
        {
           var sessions = await sessionRepo.GetAllAsync(ct);
            if (sessions is null) return Enumerable.Empty<SessionViewModel>(); ;
            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            return sessionVM;
        }

        public async Task<SessionViewModel?> GetDetailsAsync(int idSession, CancellationToken ct = default)
        {
            var Alldetails = await sessionRepo.GetSessionDetailsWhithTrainerName(idSession, ct);
            var detailAfterMapping = mapper.Map<SessionViewModel>(Alldetails);
            return detailAfterMapping;
        }

        public async Task<SessionViewModel> GetSessionDelete(int idSession, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetSessionDetailsWhithTrainerName(idSession, ct);
            if (session is null) return null;
            return mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionEditAsync(int idSession, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(idSession);
            var sessionVm = mapper.Map<UpdateSessionViewModel>(session);
            return sessionVm;
        }

        public async Task<IEnumerable<TrainerSelectViewModel?>> GetTrainerSelectAsync( CancellationToken ct = default)
        {
            var trainers = await trainerRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }


    }
    
}
