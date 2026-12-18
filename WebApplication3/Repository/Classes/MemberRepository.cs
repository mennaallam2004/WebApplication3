using WebApplication3.Entities;
using WebApplication3.Contexts;
using WebApplication3.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
namespace WebApplication3.Repository.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
       
        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions.Where(mP => mP.EndDate >= now)
                .OrderBy(mp => mp.StartDate)
                .Take(1))
                .ThenInclude(mp => mp.Plan)
                .FirstOrDefaultAsync(m => m.Id == id, ct);
        }

       
    }
}