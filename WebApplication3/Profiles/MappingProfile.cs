using AutoMapper;
using WebApplication3.Entities;
using WebApplication3.ViewModel.Members;
namespace WebApplication3.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
        }
       
    }
}
