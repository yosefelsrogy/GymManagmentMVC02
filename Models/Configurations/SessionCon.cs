
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagmentMVC02.Models.Configurations
{
    public class SessionCon : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x=>x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(x =>
            {x.HasCheckConstraint("Session_Capacity","Capacity Between 1 And 25");
                x.HasCheckConstraint("Session_EndDateAfterStart", "EndDate > StartDate");

            });
        }
    }
}
  