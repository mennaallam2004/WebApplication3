using AutoMapper;
using WebApplication3.Entities;
using WebApplication3.Repository.Classes;
using WebApplication3.Repository.Interfaces;
using WebApplication3.Services.Interfaces;
using WebApplication3.ViewModel.Members;
namespace WebApplication3.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper,IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _mapper= mapper;
           _memberShipRepository = memberShipRepository;
        }
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model,CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!IsOldEnough) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct)) return false;
            var member = _mapper.Map<Member>(model);
            var result = await _memberRepository.AddAsync(member, ct) > 0;
            return result;
        }
        public async  Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);
           //Mapping
           return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }
        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
                if (member is null) return null;
            var viewmodel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FirstOrDefault();
            if(membership is not null)
            {
                viewmodel.MembershipStatus = membership.StartDate <= now ? "Active" : "UpComing";
            }
            return viewmodel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
            if (member is null) return false;
            var now = DateTime.Now;
            if (await _memberShipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;
            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email&&m.Id!=id, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct)) return false;
            _mapper.Map(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }

}
