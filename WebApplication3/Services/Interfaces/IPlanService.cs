using WebApplication3.ViewModel.Plan;
namespace WebApplication3.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>>GetAllPlanAsync(CancellationToken ct=default);
        Task<UpdateViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct=default);
        Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct=default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct=default);
    }
}
