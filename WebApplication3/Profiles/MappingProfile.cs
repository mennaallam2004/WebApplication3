using AutoMapper;
using WebApplication3.Entities;
using WebApplication3.ViewModel.Members;
using WebApplication3.ViewModel.MemberShip;
namespace WebApplication3.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
        }

        private void MapMember()
        {
            // Map Member to MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            // Map Member to MemberDetailsViewModel
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.buildingNumber}-{s.Address.Street}-{s.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberSubscriptions.Any()
                    ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.MemberSubscriptions.Any()
                    ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());

            //from creatememberviewmodel to member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, opt=>opt.MapFrom(s => new Address
                {
                    buildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            CreateMap<Member, UpdateMemberViewModel>()
.ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.buildingNumber))
.ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
.ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
            // From UpdateMemberViewModel To Member
            CreateMap<UpdateMemberViewModel, Member>()
.ForMember(D => D.Name,     o=>o.Ignore())
.AfterMap((src, dest) =>
{
    dest.Address.buildingNumber = src.BuildingNumber;
    dest.Address.Street = src.Street;
    dest.Address.City = src.City;
    dest.UpdatedAt = DateTime.Now;
});

        }
        private void MapMemberShip()
        {
            CreateMap<MemberShip,MemberShipViewModel>()
               .ForMember(d => d.MemberName, O => O.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, O => O.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MeberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
