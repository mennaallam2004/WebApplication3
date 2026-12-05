using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication3.Entities;
namespace WebApplication3.Configuration
{
    public class MemberConfigurations :GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()")
            .HasColumnName("JoinedDate");
                base.Configure(builder);
        }
    
    }
}
