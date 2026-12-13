using WebApplication3.Services.Interfaces;
using WebApplication3.Repository.Interfaces;
using WebApplication3.ViewModel.Plan;
namespace WebApplication3.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
           var plans = await _planRepository.GetAllAsync(ct:ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
        }
        
        public async Task<UpdateViewModel?> GetPlanToUpdateAsync(int PlanId, CancellationToken ct = default)
        {
           var plan =await _planRepository.GetByIdAsync(PlanId, ct:ct);
            if (plan is null ||!plan.IsActive) return null;
            if (await HasCurrentMemberShipAsync(PlanId, ct)) return null;

            return new UpdateViewModel()
            {
                Price = plan.Price,
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };
           
        }

        public async Task<bool> ToggleActivationAsync(int Planid,  CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(Planid, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMemberShipAsync(Planid, ct)))
            return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int PlanId, UpdateViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;
            if (await HasCurrentMemberShipAsync(PlanId, ct))
                return false;
            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }
        #region helper methods
        private Task<bool> HasCurrentMemberShipAsync(int planId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            return _memberShipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > now, ct);
        }
        #endregion

    }
}
