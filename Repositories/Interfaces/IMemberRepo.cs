using GymManagmentMVC02.Models;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    }
}
