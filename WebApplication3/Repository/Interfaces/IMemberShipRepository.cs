using WebApplication3.Entities;
using System.Linq.Expressions;
namespace WebApplication3.Repository.Interfaces
{
    public interface IMemberShipRepository
    {
          Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
        

    }
}
