using Microsoft.EntityFrameworkCore;
using WebApplication3.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace WebApplication3.Configuration
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(m=>m.Id);
            builder.Property(x=> x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.HasOne(m => m.Plan)
                .WithMany(p => p.PlanSubscriptions)
                .HasForeignKey(m => m.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
