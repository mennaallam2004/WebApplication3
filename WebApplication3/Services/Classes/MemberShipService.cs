using AutoMapper;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Data;
using WebApplication3.Entities;
using WebApplication3.Repository.Classes;
using WebApplication3.Repository.Interfaces;
using WebApplication3.Services.Interfaces;
using WebApplication3.ViewModel.Members;
using WebApplication3.ViewModel.MemberShip;
using WebApplication3.ViewModel.Plan;
namespace WebApplication3.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository, IMapper mapper,
            IPlanRepository planRepository, IMemberRepository memberRepository)
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberships = await _memberShipRepository.GetALLMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;

            var plan = await _planRepository.GetByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if (startDate.Date < now.Date) return false;

            var latestEndDate = await _memberShipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var entity = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _memberShipRepository.AddAsync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MeberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MeberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPLansForDropDownAsync(CancellationToken ct = default)
        {
            var plans =await _planRepository.GetAllAsync(p => p.IsActive);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        async Task<bool> IMemberShipService.CancelMemberShipAsync(int membershipId, CancellationToken ct)
        {
         var now =DateTime.Now;
         var membership = await _memberShipRepository.FirstOrDefaultAsync(m => m.Id == membershipId && m.EndDate > now, tracking: true, ct: ct);
            if (membership is null) return false;
            int affected;
            if (membership.StartDate > now)
            {
                affected = await _memberShipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _memberShipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }

    }
}