using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Entities;
namespace WebApplication3.Contexts
{
    public class GymDbContext : DbContext
    {
      
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        
           
       // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
           // optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=true;TrustServerCerticate=true");
      //  }
            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            }
            #region
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Plan> Plans { get; set; }

        #endregion
    }
}
