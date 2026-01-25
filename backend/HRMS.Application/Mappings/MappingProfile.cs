using AutoMapper;
using HRMS.Application.DTOs.Auth;
using HRMS.Application.DTOs.Contract;
using HRMS.Application.DTOs.Jobs;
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

            // CONTRACT MAPPINGS
            CreateMap<ContractCreateDto, EmployeeContract>()
                .ForMember(dest => dest.ContractType, opt => opt.MapFrom(src => (HRMS.Domain.Enums.ContractType)src.ContractTypeId));

            // JOB MAPPINGS
            CreateMap<JobCreateDto, JobAssignment>();
            CreateMap<JobAssignment, JobResponseDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager.FullName))
                .ForMember(dest => dest.Updates, opt => opt.MapFrom(src => src.Updates));
            CreateMap<TaskUpdate, TaskUpdateDto>();
        }
    }
}
