using AutoMapper;
using AutoMapper.Execution;
using WebApplication2.ModelViews.Member;
namespace WebApplication2.Profils
{
    public class Profile: AutoMapper.Profile
    {
        public Profile() {
            membermapper();
           
        }
        private void membermapper()
        {
            CreateMap<Entites.Member, MemberIIndexModelView>().ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Entites.Member, MemberdetailModelView>().ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
       .ForMember(des => des.Adress, opt => opt.MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
       .ForMember(des => des.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString()))
       .ForMember(des => des.planName, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Plane.Name))
       .ForMember(des => des.Membershipstatus, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().Status))
   .ForMember(des => des.MembershipStartdate, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().StartDate))
   .ForMember(des => des.MembershipEnddate, opt => opt.MapFrom(src => src.MemberSubscriptions.FirstOrDefault().EndDate));

        }
       
    }
}
