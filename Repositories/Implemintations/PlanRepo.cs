using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class PlanRepo : IplanRepo
    {
        private readonly GymDbContext DbContext;
        public PlanRepo(GymDbContext cont)
        {
            this.DbContext = cont;
        }
        public async Task<List<Plans>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await DbContext.Plans.AsNoTracking().ToListAsync();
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
