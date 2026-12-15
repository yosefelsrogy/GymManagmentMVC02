using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class GenericRepo<TEntity> : IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext DbContext;
        public GenericRepo(GymDbContext dbcontext)
        {
            DbContext = dbcontext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await DbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await DbContext.Set<TEntity>().FindAsync(new object[] { id }, ct);
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            DbContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }


        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await DbContext.Set<TEntity>().AnyAsync(exp, ct);
        }



        public async Task<int> UpdateAsync( CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            DbContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }   
        
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await DbContext.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving changes: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return exp is null ? await DbContext.Set<TEntity>().CountAsync(ct) :
                    await DbContext.Set<TEntity>().CountAsync(exp, ct);

        }
        
    }
}
