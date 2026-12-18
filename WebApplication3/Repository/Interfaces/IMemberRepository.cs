using System.Linq.Expressions;
using WebApplication3.Entities;

namespace WebApplication3.Repository.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
       
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct=default);
        
    }


}
