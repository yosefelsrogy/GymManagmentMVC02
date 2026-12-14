using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class PlanRepo : GenericRepo<Plans>, IplanRepo
    {

        private readonly GymDbContext DbContext;
        public PlanRepo(GymDbContext cont) : base(cont)
        {
            this.DbContext = cont;
        }
        public async Task<List<Plans>> GetAllPlansAsync(Expression<Func<Plans, bool>>? predicate, CancellationToken ct = default)
        {

            return predicate is null ?
                await DbContext.Plans.AsNoTracking().ToListAsync()
                : await DbContext.Plans.AsNoTracking().Where(predicate).ToListAsync();
        }


        public async Task<Plans?> GetPlanByIdAsync(int Id, CancellationToken ct = default)
        {
            return await DbContext.Plans.FindAsync([Id], cancellationToken: ct);
        }

        public async Task<int> SaveChangeAsync(CancellationToken ct = default)
        {
            try
            {
                return await DbContext.SaveChangesAsync(cancellationToken: ct);
            }
            catch (Exception ex)
            {
               Console.WriteLine($"Error saving changes: {ex.Message}");
                return 0;
            }
           
        }
    }
}
