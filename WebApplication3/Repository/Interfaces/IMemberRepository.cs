using System.Linq.Expressions;
using WebApplication3.Entities;
namespace WebApplication3.Repository.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct=default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct=default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member,bool>> predicate, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> DeleteAsync(Member entity, CancellationToken ct = default);
    }


}
