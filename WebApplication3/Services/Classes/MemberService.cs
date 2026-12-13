using WebApplication3.ViewModel.Members;
using WebApplication3.Services.Interfaces;
using WebApplication3.Repository.Interfaces;
using AutoMapper;
using WebApplication3.Entities;
namespace WebApplication3.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper= mapper;
        }
        public async  Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);
           //Mapping
           return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }
    }
}
