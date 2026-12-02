using AutoMapper;
using Travel.Web.DTOs.UserDtos;
using Travel.Web.Entities;

namespace Travel.Web.Mappings
{
    public class UserMappings : Profile
    {
        public UserMappings()
        {
            CreateMap<AppUser, LoginDto>().ReverseMap();
            CreateMap<RegisterDto, AppUser>()
    .ForMember(d => d.FullName, o => o.MapFrom(s => (s.FirstName + " " + s.LastName).Trim()))
    .ForMember(d => d.Id, o => o.Ignore())
    .ForMember(d => d.PasswordHash, o => o.Ignore())
    .ForMember(d => d.Role, o => o.Ignore())
    .ForMember(d => d.CreatedAt, o => o.Ignore());
        }
    }
}
