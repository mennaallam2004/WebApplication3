using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;
namespace WebApplication3.Configuration
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.ToTable(T =>
            {

                T.HasCheckConstraint("PlanDurationConstraint", "DurationDays Between 1 and 365");
            });
        }
    }
}
