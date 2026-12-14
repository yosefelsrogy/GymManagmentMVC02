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
                t.HasCheckConstraint("CK_Plans_DurationDays", "[DurationDays] BETWEEN 1 AND 365");
            });
            builder.Property(x=>x.Price ).HasPrecision(18, 2);


        }

    }
}
