using AutoMapper;
using WebApplication2.entites;
using WebApplication2.ViewModels.MemberViewModels;
using WebApplication2.ViewModels.PlanViewModels;

namespace WebApplication2.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapPlan();
        }




        private void MapMember()
        {
            CreateMap<member, MemberViewModel>();

            CreateMap<member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => $"{src.addrese.buildnumber} - {src.addrese.city} - {src.addrese.street}"))
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src => src.dateofbirth.ToShortDateString()))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.manymembership.Select(m => m.oneplan.name).FirstOrDefault()));

            CreateMap<CreateMemberViewModel, member>()
                .ForMember(dest => dest.dateofbirth,
                    opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.addrese,
                    opt => opt.MapFrom(src => new addrese
                    {
                        city = src.City,
                        buildnumber = src.BuildingNumber,
                        street = src.Street
                    }));

            CreateMap<member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.addrese.buildnumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.addrese.city))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.addrese.street));

            CreateMap<UpdateMemberViewModel, member>()
                .ForMember(dest => dest.name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.addrese.buildnumber = src.BuildingNumber;
                    dest.addrese.city = src.City;
                    dest.addrese.street = src.Street;
                });
        }

        private void MapPlan()
        {
            CreateMap<plan, PlanViewModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.describtion));

            CreateMap<plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.describtion));

            CreateMap<UpdatePlanViewModel, plan>()
                .ForMember(dest => dest.name, opt => opt.Ignore())
                .ForMember(dest => dest.describtion, opt => opt.MapFrom(src => src.Description));
        }
    }
}
