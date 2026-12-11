using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Contexts;
using WebApplication3.Entities;
using WebApplication3.Repository.Interfaces;
namespace WebApplication3.Repository.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext)
        {
          _dbContext = dbContext;
        }
       public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default)
        {
           return await _dbContext.MemberShips.AnyAsync(predicate, ct);
        }  
    }
}

   