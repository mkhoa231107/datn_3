using AutoMapper;
using HRMS.Application.DTOs.Auth;
using HRMS.Domain.Entities;
using System.Linq;

namespace HRMS.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // USER & AUTH MAPPINGS
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles, 
                    opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.Role.RoleName).ToArray()));
        }
    }
}
