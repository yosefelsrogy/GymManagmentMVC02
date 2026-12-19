using GymManagement.ViewModels.SessionViewModels;
using GymManagmentMVC02.ViewModels.Trainer;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default);
        Task<bool> CreateAsync(CreateSessionViewModel vm, CancellationToken ct = default);
        Task<SessionViewModel?> GetDetailsAsync(int idSession,CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionEditAsync(int idSession,CancellationToken ct = default);
        Task<bool> CheckUpdateAcync(UpdateSessionViewModel vm,CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel?>> GetTrainerSelectAsync(CancellationToken ct =default);

        Task<SessionViewModel> GetSessionDelete(int idSession,CancellationToken ct = default);
        Task<bool> DeleteSessionAcync(int id, CancellationToken ct = default);
    }
}
