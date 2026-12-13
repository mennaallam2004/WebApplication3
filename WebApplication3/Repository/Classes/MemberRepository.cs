using WebApplication3.Entities;
using WebApplication3.Contexts;
using WebApplication3.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace WebApplication3.Repository.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(cancellationToken: ct);
        }
    }
}