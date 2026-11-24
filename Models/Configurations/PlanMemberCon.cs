using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentMVC02.Models.Configurations
{
    public class PlanMemberCon : IEntityTypeConfiguration<PlanMember>
    {
        public void Configure(EntityTypeBuilder<PlanMember> builder)
        {
            builder.ToTable("MemberShips");
            builder.HasKey(pm => pm.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
        }
    }
}
