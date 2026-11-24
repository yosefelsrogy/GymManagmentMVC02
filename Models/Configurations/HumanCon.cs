using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentMVC02.Models.Configurations
{
    public class HumanCon<T> : IEntityTypeConfiguration<T> where T : Human
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> builder)
        {
            builder.Property(h => h.Name).IsRequired().HasColumnType("varchar(50)");
            builder.Property(h => h.Email).IsRequired().HasColumnType("varchar(100)");
            builder.Property(h => h.Phone).IsRequired().HasColumnType("varchar(11)");
            builder.Property(h => h.DOB).IsRequired();
            builder.Property(h => h.Gender).IsRequired();
            builder.ComplexProperty(x => x.Address);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Human_EmailFormate", "Email LIKE '_%@_%.com'");
                t.HasCheckConstraint("Human_PhoneFormate", "LEN(Phone) = 11 AND (Phone LIKE '011%' or Phone LIKE '010%' or Phone LIKE '012%' or Phone LIKE '015%' )");
            });
        }
    }
}
