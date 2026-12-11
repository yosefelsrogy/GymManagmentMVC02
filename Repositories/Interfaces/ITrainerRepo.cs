using GymManagmentMVC02.Models;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);

        Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
    }
}
