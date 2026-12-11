using AutoMapper.Execution;
using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class TrainerRepo : ITrainerRepo
    {
        private readonly GymDbContext DbContext;
        public TrainerRepo(GymDbContext dbcontext)
        {
            DbContext = dbcontext;
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            DbContext.Trainers.Add(trainer);
            return await SaveAsync(ct);
        }

        public  Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return  DbContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            DbContext.Trainers.Remove(trainer);
            return await SaveAsync(ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await DbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await DbContext.Trainers.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(Trainer trainer, CancellationToken ct = default)
        {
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
    }
}
