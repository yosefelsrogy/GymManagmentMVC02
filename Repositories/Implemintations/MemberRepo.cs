using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class MemberRepo : IMemberRepo
    {
        private readonly GymDbContext DbContext;
        public MemberRepo(GymDbContext dbcontext)
        {
            DbContext = dbcontext;
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await DbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await DbContext.Members.FindAsync(id, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            DbContext.Members.Add(member);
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

        public async Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await DbContext.Members.AnyAsync(exp, ct);

        }



        public async Task<int> UpdateAsync(Member member, CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
           DbContext.Members.Remove(member);
            return await  SaveAsync(ct);
        }

    }
}