using GymManagmentMVC02.Models;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<int> UpdateAsync(Member member, CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);

        Task<bool> CheckEmailPhoneAsync(Expression<Func<Member,bool>> exp, CancellationToken ct = default );
    }
}
