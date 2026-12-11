using AutoMapper;
using GymManagement.ViewModels.Trainer;
using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Repositories.Interfaces;
using GymManagmentMVC02.Services.Interfaceis;
using GymManagmentMVC02.ViewModels;
using GymManagmentMVC02.ViewModels.Trainer;

namespace GymManagmentMVC02.Services.Implementation
{
    public class TrainerService : ITrainerService
    {

        public readonly IMemberRepo _memberRepo;
        public readonly IMapper _mapper;
        public readonly IMemberShipRepo _MemberShipRepo;
        public readonly ITrainerRepo _trainerRepo;
        public TrainerService(IMemberRepo MemRepo, IMapper mapper, IMemberShipRepo memberShipRepo, ITrainerRepo trainerRepo)
        {
            _memberRepo = MemRepo;
            this._mapper = mapper;
            this._MemberShipRepo = memberShipRepo;
            this._trainerRepo = trainerRepo;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAlllAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllAsync(ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Gender = t.Gender.ToString(),
            });
        }

        async Task<bool> ITrainerService.AddAsync(CreateTrainerViewModel CreateTrainerVM, CancellationToken ct)
        {
            if (await _trainerRepo.CheckEmailPhoneAsync(m => m.Email == CreateTrainerVM.Email || m.Phone == CreateTrainerVM.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(CreateTrainerVM);
            var Result = await _trainerRepo.AddAsync(trainer, ct) > 0;
            return Result;
        }

        async Task<bool> ITrainerService.DeleteTrainerAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return false;

            var flag = await _MemberShipRepo.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if (flag) return false;

            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;
        }


         async Task<TrainerDetailsViewModel> ITrainerService.GetTrainerDetailsAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);

            var trainerVM = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return trainerVM;
        }

         async Task<TrainerUpdateViewModel> ITrainerService.GetTrainerForUpdateAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer == null) return null;
            return _mapper.Map<TrainerUpdateViewModel>(trainer);
        }

         async Task<bool> ITrainerService.UpdateTrainerAsync(int id, TrainerUpdateViewModel updateTrainerVM, CancellationToken ct)
        {
            var trainer = await _trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return false;

            var emailPhoneExists = await _trainerRepo.CheckEmailPhoneAsync(m => m.Id != id && (m.Email == updateTrainerVM.Email || m.Phone == updateTrainerVM.Phone), ct);
            if (emailPhoneExists)
            {
                return false;
            }

            _mapper.Map(updateTrainerVM, trainer);


            return await _trainerRepo.UpdateAsync(trainer, ct) > 0;
        }

    }
}
