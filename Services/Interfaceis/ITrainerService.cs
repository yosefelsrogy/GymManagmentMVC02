using GymManagement.ViewModels.Trainer;
using GymManagement.ViewModels.Trainers;
using GymManagmentMVC02.ViewModels;
using GymManagmentMVC02.ViewModels.Trainer;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAlllAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<TrainerUpdateViewModel> GetTrainerForUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, TrainerUpdateViewModel updateTrainerVM, CancellationToken ct = default);
        Task<bool> AddAsync(CreateTrainerViewModel CreateTrainerVM, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
