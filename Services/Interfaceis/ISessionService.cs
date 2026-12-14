using GymManagement.ViewModels.SessionViewModels;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Services.Interfaceis
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessions(CancellationToken ct = default);
    }
}
