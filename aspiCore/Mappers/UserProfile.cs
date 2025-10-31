using aspiCore.Dtos.Auth;
using aspiCore.Dtos.User;
using aspiCore.Model;
using AutoMapper;

namespace aspiCore.Mappers
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<RegisterDto, User>().ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.Roles.Select(r => new Role { NameRole = r }).ToList()));
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.Roles.Select(r => r.NameRole).ToList()));

        }
    }
}
