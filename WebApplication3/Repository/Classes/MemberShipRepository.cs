using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.Repository.Interfaces;
namespace WebApplication3.Repository.Classes
{
    public class MemberShipRepository :GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
          _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetALLMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking()
            .Include(m => m.Plan)
            .Include(m => m.Member);
            if (predicate is not null) query = query.Where(predicate);
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
        .Where(m => m.MemberId == memberId && m.EndDate > now)
         .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}

   