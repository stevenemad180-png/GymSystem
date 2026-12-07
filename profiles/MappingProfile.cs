
using AutoMapper;
using gym.Models.Entities;
using gym.ViewModels.Member;

namespace gym.profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Member Entity -> MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.Gender,
                    opt => opt.MapFrom(s => s.Gender.ToString()));

            // CreateMemberViewModel -> Member Entity
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }))
                .ForMember(d => d.DateOfBirth, opt =>
                    opt.MapFrom(s => s.DateOfBirth.ToDateTime(TimeOnly.MinValue)));

            // MemberToUpdateViewModel -> Member Entity
            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            // Member Entity -> MemberToUpdateViewModel
            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(d => d.BuildingNumber,
                    opt => opt.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street,
                    opt => opt.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City,
                    opt => opt.MapFrom(s => s.Address.City));



            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(d => d.Name, opt => opt.Ignore())
                .ForPath(d => d.Address.BuildingNumber,
                    opt => opt.MapFrom(s => s.BuildingNumber))
                .ForPath(d => d.Address.City,
                    opt => opt.MapFrom(s => s.City))
                .ForPath(d => d.Address.Street,
                    opt => opt.MapFrom(s => s.Street));
        }
    }
}
