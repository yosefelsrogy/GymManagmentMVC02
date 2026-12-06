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
            builder.Property(x=>x.Price ).HasPrecision(18, 2);

            //seading
            builder.HasData(
                new Plans { Id = 1, Name = "Basic Plan", Description = "Basic fitness plan", DurationDays = 30, Price = 400m },
                new Plans { Id = 2, Name = "Premium Plan", Description = "Premium fitness plan", DurationDays = 90, Price = 850m },
                new Plans { Id = 3, Name = "Vip Plan", Description = "Vip fitness plan", DurationDays = 365, Price = 1500m }
            );

        }

    }
}
