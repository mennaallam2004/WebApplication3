using WebApplication3.Entities;
using System.Linq.Expressions;
namespace WebApplication3.Repository.Interfaces
{
    public interface IMemberShipRepository:IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetALLMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);

      Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct= default);
    }
}
