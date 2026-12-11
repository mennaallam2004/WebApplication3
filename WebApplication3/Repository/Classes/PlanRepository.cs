using WebApplication3.Entities;
using WebApplication3.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;
namespace WebApplication3.Repository.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext ;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync();
        }
        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
