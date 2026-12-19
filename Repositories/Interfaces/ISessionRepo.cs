using GymManagement.ViewModels.SessionViewModels;
using GymManagmentMVC02.Models;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface ISessionRepo: IGenericRepo<Session>
    {
       Task<Session?> GetSessionDetailsWhithTrainerName(int id,CancellationToken ct=default);
    }
}
