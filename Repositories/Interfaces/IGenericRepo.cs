using GymManagmentMVC02.Models;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync( CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<int>  CountAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
    }
}
