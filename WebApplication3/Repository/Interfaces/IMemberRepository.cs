using WebApplication3.Entities;
namespace WebApplication3.Repository.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct=default);
    }
}
