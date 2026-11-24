using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace GymManagmentMVC02.Models.Configurations
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase=GymDb;Trusted_Connection=true;TrustServerCertificate=true");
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
