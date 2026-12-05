using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;
namespace WebApplication3.Configuration
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("nvarchar")
                .HasMaxLength(50);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);
            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GYMUser_EmailCheck", "Email LIKE '%@_%.%'");
                T.HasCheckConstraint("GYMUser_PhoneCheck", "LEN(Phone) = 11 AND( Phone LIKE '01%' OR Phone LIKE '015%')");
            });

        }
    }
}