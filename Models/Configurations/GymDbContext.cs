using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace GymManagmentMVC02.Models.Configurations
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

     
        #region Dbsets
            public DbSet<Member>Members { get; set; }
            public DbSet<Trainer>Trainers { get; set; }
            public DbSet<PlanMember>PlanMembers { get; set; }
            public DbSet<Plans>Plans { get; set; }
            public DbSet<Session>Sessions { get; set; }
        #endregion
    }
}
