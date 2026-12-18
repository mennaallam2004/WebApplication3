using WebApplication3.ViewModel.MemberShip;
using WebApplication3.ViewModel.Members;
using WebApplication3.ViewModel.Plan;
namespace WebApplication3.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPLansForDropDownAsync(CancellationToken ct = default);
       
        Task<IEnumerable<MeberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
     
        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct=default);

    }
}
