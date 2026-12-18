using System.Linq.Expressions;
using WebApplication3.Entities;
namespace WebApplication3.Repository.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate=null, CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int>UpdateAsync(CancellationToken ct= default);
    }
}
