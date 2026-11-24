using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagmentMVC02.Models.Configurations
{
    public class PlansCon: IEntityTypeConfiguration<Plans>
    {
        public void Configure(EntityTypeBuilder<Plans> builder)
        {
            builder.ToTable(t =>
            {
                builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
                t.HasCheckConstraint("Plans_Duration", "DurationDays Between 1 And 365");
            });
        }

    }
}
